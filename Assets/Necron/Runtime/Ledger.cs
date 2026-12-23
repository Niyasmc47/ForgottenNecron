using UnityEngine;

namespace Necron
{
    [System.Serializable]
    public sealed partial class Ledger
    {
        public const int Version=10, MaxLevel=30, SkillCap=5;
        public int version=Version, revision, coins, ore, wins, runs, hero;
        public int[] xp=new int[6], skills=new int[6], equipped={0,3,5,6,7,8};
        // -1 means undiscovered. Unique ownership by catalog ID.
        public int[] ranks={0,-1,-1,0,-1,0,0,0,0,-1,-1,-1,-1,-1,-1,-1,-1,-1}, mastery=new int[18];
        public float[] gains={.76f,.36f,.34f,.74f};
        public bool muted, auto, reduced;

        public static int Threshold(int level)=>25*level*(level-1);
        public int Level
        {
            get
            {
                int n=1;
                while(n<MaxLevel && xp[hero]>=Threshold(n+1)) n++;
                return n;
            }
        }
        public int ClassMastery
        {
            get
            {
                int count=0;
                for(int i=0;i<mastery.Length;i++) if((int)Weapon.All[i].Owner==hero) count+=mastery[i];
                return count;
            }
        }
        public int Held=>equipped[hero];
        public bool Equip(int id)
        {
            if(id!=-1 && ((uint)id>=ranks.Length || ranks[id]<0 || (int)Weapon.All[id].Owner!=hero)) return false;
            equipped[hero]=id;
            return true;
        }

        public Kit Stats(int id)
        {
            if((uint)id>=ranks.Length || (int)Weapon.All[id].Owner!=hero) return null;
            var k=new Kit(id);
            int level=Level-1;
            k.Life+=level*5+Mathf.Min(10,ClassMastery/12)*2;
            k.Armor+=level/4;
            k.Power=k.PowerAt(ranks[id],Level,mastery[id]);
            k.SkillRank=skills[hero];
            k.Spell+=level*2+skills[hero]*10;
            k.Haste+=level*.009f;
            k.Crit+=level*.003f;
            k.Multiplier+=level*.01f;
            k.Speed+=level*.025f;
            ApplyRelic(k);
            Outfit(k);
            TrainKit(k,id);
            return k;
        }

        public int Rank(bool skill)=>skill?skills[hero]:Held<0?-1:ranks[Held];
        public int Cost(bool skill)=>24+Rank(skill)*18;
        public int Materials(bool skill)=>1+Rank(skill);
        public bool Upgrade(bool skill,int expected)
        {
            int rank=Rank(skill);
            if(expected!=rank || rank<0 || rank>=(skill?SkillCap:Weapon.Cap) ||
                coins<Cost(skill) || ore<Materials(skill)) return false;
            coins-=Cost(skill);
            ore-=Materials(skill);
            if(skill) skills[hero]++;
            else ranks[Held]++;
            return true;
        }

        static bool Range(int[] data,int size,int low,int high=100000000)
        {
            if(data==null || data.Length!=size) return false;
            foreach(int v in data) if(v<low || v>high) return false;
            return true;
        }
        public bool Valid()
        {
            if(options==null || !options.Valid() || !PacksValid() || guide==null || !guide.Valid() || history==null || !history.Valid() || cleared<0 || cleared>5 || mode<0 || mode>OpenMode || depth<0 || depth>1000000 ||
                shards<0 || shards>100000000 || trophies<0 || trophies>31 || attuned<0 || attuned>5 || attuned>0 && (trophies&(1<<(attuned-1)))==0) return false;
            if(!OutfitsValid() || version!=Version || revision<0 || revision>=int.MaxValue || (uint)hero>=6 ||
                !Range(new[]{coins,ore,runs,wins},4,0) || wins>runs ||
                !Range(xp,6,0) || !Range(skills,6,0,SkillCap) || !Range(equipped,6,-1,17) ||
                !Range(ranks,18,-1,Weapon.Cap) || !Range(mastery,18,0) || gains==null || gains.Length!=4) return false;
            foreach(float f in gains) if(!(f>=0 && f<=1)) return false;
            for(int i=0;i<6;i++)
            {
                int id=equipped[i];
                if(ranks[Calling.All[i].First]<0 || id>=0 && (ranks[id]<0 || (int)Weapon.All[id].Owner!=i)) return false;
            }
            return Trained();
        }
    }

    public sealed partial class Expedition
    {
        public readonly Route Route;
        readonly Ledger book;
        readonly int hero, weapon;
        public int Coins, Ore, Experience;
        public string Finds="";
        public bool Challenge { get; private set; }
        public bool SidePaid { get; private set; }
        public int Carry { get; private set; }
        public Duel Battle { get; private set; }
        // Each row specifies clear rewards separately from kills.
        static readonly (int coins,int ore,int xp,int item)[] Payouts={
            (12,1,20,-1),(12,1,20,2),(12,1,20,4),(12,1,20,1),(77,6,100,-1)
        };
        public readonly bool Deep;
        public readonly int Floor;
        public Expedition(Ledger ledger,int seed,bool deep=false):this(ledger,seed,deep && ledger.wins>0?1:0) {}
        public Expedition(Ledger ledger,int seed,int floor,bool circuit=false,int day=0,bool standard=false)
        {
            if(!ledger.CanVisit(floor)) throw new System.ArgumentOutOfRangeException(nameof(floor));
            Floor=floor; Deep=floor>0;
            if(!ledger.Valid() || !standard && ledger.Held<0) throw new System.ArgumentException("Equip a weapon before entry");
            book=ledger; hero=book.hero; Day=day; Standard=standard;
            weapon=standard?Calling.All[hero].First:book.Held;
            Route=new Route(seed,Deep,floor==5?1+book.depth%4:floor,day>0?0:book.mode,floor==5?5+book.depth:0,circuit);
            book.runs++;
            Carry=KitForRun().Life;
        }
        public Duel Enter(DuelRules rules)
        {
            if(Route.State!=Gate.Sealed || Battle!=null || book.hero!=hero || !Standard && book.Held!=weapon) return null;
            var kit=KitForRun();
            Route.Gifts.Apply(kit);
            kit.RoomNumber=Route.Index+1;
            var room=Route.Here;
            if(Route.Index>0) room=new Chamber(room.Name,Route.Map.Position,room.Night,room.Wave,room.Pillars){Bounds=room.Bounds,Shape=room.Shape,Threat=room.Threat,Elite=room.Elite};
            return Battle=new Duel(rules,room,kit,Route.Seed+Route.Index,Carry);
        }
        public bool Settle()
        {
            if(Battle==null || !Battle.Finished) return false;
            if(last==Battle) return false;
            last=Battle;
            book.guide.Observe(Battle);
            Dealt+=Battle.Dealt; Taken+=Battle.Taken; Blocks+=Battle.Blocks;
            if(Challenge)
            {
                Challenge=false;
                Route.Map.Begin(Battle.Player);
                Carry=Battle.Health;
                if(Battle.State==Outcome.Fallen) Route.FailSide();
                else { Route.Map.Visited[1]=true; Bonus(42,3); }
                return true;
            }
            if(!Route.Resolve(Battle.State)) return false;
            int kills=0;
            foreach(var h in Battle.Mob) if(h.Dead) kills++;
            bool clear=Route.State!=Gate.Lost;
            var reward=Payouts[Route.Index];
            int gold=kills*6+(clear?reward.coins:0);
            int ore=clear?reward.ore:0;
            int xp=kills*10+(clear?reward.xp:0);
            if(Deep && clear) { ore+=1+Floor/3; gold+=8+4*Floor; xp+=10*Floor; }
            if(clear)
            {
                int level=Route.Threat.Mode;
                gold+=level*7; xp+=level*6; ore+=level/2;
                if(Battle.Room.Elite!=Trait.None) { gold+=12; ore++; }
            }
            if(clear && Route.Threat.Rule==4) { ore*=2; gold*=2; }
            if(Route.State==Gate.Won)
            {
                book.Victory(Floor);
                book.guide.classes|=1<<hero;
                book.guide.mode=Mathf.Max(book.guide.mode,Route.Threat.Mode);
                Record(book.history);
                int tier=Route.Tier;
                book.trophies|=1<<tier;
                Finds+="  + "+Regents.Relics[tier];
                book.shards+=Floor==5?3+Mathf.Min(5,book.depth/5):1;
                int drop=Regents.Drops[tier];
                if(book.ranks[drop]<0) { book.ranks[drop]=0; Finds+="  + "+Weapon.All[drop].Name; }
                else ore+=2;
            }
            else if(clear && Battle.Room.Elite!=Trait.None && new System.Random(Route.Seed+Route.Index).Next(100)<25+10*Route.Threat.Mode)
                book.shards++;
            if(clear && reward.item>=0)
            {
                int id=reward.item;
                if(book.ranks[id]<0)
                {
                    book.ranks[id]=0;
                    Finds+="  + "+Weapon.All[id].Name;
                }
                else ore++;
            }
            if(clear && Route.Final)
            {
                for(int id=9;id<18;id++)
                    if((int)Weapon.All[id].Owner==hero && book.ranks[id]<0)
                    {
                        book.ranks[id]=0;
                        Finds+="  + "+Weapon.All[id].Name;
                        break;
                    }
            }
            if(clear && Route.Index>=1)
            {
                int before=book.ore;
                string item=Loot.Award(book,Route.Seed+Route.Index*321,Route.Final,Route.Threat.Points);
                Ore+=book.ore-before;
                if(item!="") Finds+=" + "+item;
            }
            book.mastery[weapon]+=kills;
            book.coins+=gold; Coins+=gold;
            book.ore+=ore; Ore+=ore;
            book.xp[hero]+=xp; Experience+=xp;
            Carry=Battle.Health;
            Route.Map.Begin(Battle.Player);
            return true;
        }
        public bool Cross(int choice)
        {
            if(!Route.Choose(choice)) return false;
            book.guide.Learn(Route.Gifts);
            return true;
        }
        void Bonus(int gold,int ore)
        {
            book.coins+=gold; Coins+=gold;
            book.ore+=ore; Ore+=ore;
            int before=book.ore;
            string item=Loot.Award(book,Route.Seed+Coins,ore>=3);
            Ore+=book.ore-before;
            if(item!="") Finds+=" + "+item;
            if(ore>=3) book.shards++;
            SidePaid=true;
        }
        public void Visit(DuelRules rules)
        {
            if(Challenge || Route.State is not (Gate.Open or Gate.Won)) return;
            var m=Route.Map;
            SidePaid=false;
            if(m.HasSpring && !m.Rested && Depths.Inside(m.Extra[3],m.Position,2))
            {
                m.Rested=true;
                Carry=Mathf.Min(Battle.Loadout.Life,Carry+40);
                Bonus(12,1);
            }
            for(int i=0;i<3;i++)
            {
                if(m.Visited[i] || !Depths.Inside(m.Wings[i],m.Position,.7f)) continue;
                if(i!=1)
                {
                    if(Vector2.Distance(m.Position,m.Wings[i].center)>1.8f) continue;
                    m.Visited[i]=true;
                    if(i==2) book.guide.secret=true;
                    Bonus(i==0?20:35,i==0?1:3);
                    continue;
                }
                Challenge=true;
                var center=m.Wings[1].center;
                float y=center.y+Mathf.Sign(center.y)*4;
                var wave=new Spawn[]{new(Kind.Seer,center.x+4,y),new(Kind.Sentinel,center.x-4,y)};
                if(m.Circuit) wave=new[]{wave[0],wave[1],new Spawn(Kind.Hound,center.x,center.y,3)};
                var side=new Chamber("Challenge Room",m.Position,true,wave){Bounds=m.Wings[i],Threat=Route.Threat,Elite=Route.Threat.Elite(3,0,Route.Seed)};
                var kit=KitForRun();
                Route.Gifts.Apply(kit);
                kit.RoomNumber=Route.Index+1;
                Battle=new Duel(rules,side,kit,Route.Seed,Carry);
            }
        }
        public bool Travel(Vector2 delta)
        {
            if(Challenge || !Route.Map.Walk(delta,Route)) return false;
            Carry+=Day>0 && Day%2==0?14:28;
            Battle=null;
            return true;
        }
    }
}
