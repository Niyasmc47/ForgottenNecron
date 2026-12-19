using UnityEngine;

namespace Necron
{
    public sealed partial class Duel
    {
        public readonly Kit Loadout;
        public readonly Chamber Room;
        public readonly Hostile[] Mob;
        public readonly Missile[] Shots=new Missile[36];
        readonly System.Random rng;
        int target;
        float grace, spacing, ambush, companionTime, companionWait;
        public Vector2 Ally { get; private set; }
        public bool Summoned=>companionTime>0 && !Finished;
        public int Souls { get; private set; }
        int companionPower;
        Cue Support(float dt)
        {
            ambush-=dt;
            if(!Summoned) return Cue.None;
            companionTime-=dt; companionWait-=dt;
            bool hunter=Loadout.Gear.Owner==Role.Necromancer;
            if(hunter) Ally=Walk(Vector2.MoveTowards(Ally,Foe,dt*8));
            if(companionWait>0) return Cue.None;
            var v=Foe-Ally;
            if(hunter && v.magnitude>1.65f) return Cue.None;
            companionWait=hunter?.55f:.65f;
            if(hunter) { Damage(Focus,companionPower,.1f); return Cue.Hit; }
            Launch(Ally,v.normalized,companionPower,false,true,Element.Shock);
            return Cue.Fire;
        }
        Hostile Focus=>Mob[target];
        public int Target=>target;
        public float Ability { get; private set; }
        public Vector2 Pulse { get; private set; }
        public Vector2 Contact { get; private set; }
        public float Period(int cut)=>Loadout?.Period(cut)??rules.Period(cut);
        public float Lead(int cut)=>Loadout==null?rules.Lead(cut):Period(cut)*(Loadout.Ranged?.38f:cut==3?.30f:.22f);
        float Reach=>Loadout==null?rules.reach:Loadout.Gear.Reach+(Loadout.Ranged?0:.5f*Loadout.Echo);
        Vector2 Walk(Vector2 v)=>Room?.Walk(v,rules.radius)??Vector2.ClampMagnitude(v,rules.radius);

        public Duel(DuelRules settings,Chamber room,Kit kit,int seed,int hp)
        {
            rules=settings; Room=room; Loadout=kit;
            rng=new System.Random(seed);
            Player=room?.Entry??new Vector2(-2.14f,-1.47f);
            Mob=new Hostile[room?.Wave.Length??1];
            for(int i=0;i<Mob.Length;i++)
            {
                var spawn=room==null?new Spawn(Kind.Husk,-Player.x,-Player.y):room.Wave[i];
                Mob[i]=new Hostile(spawn,rules,room==null);
            }
            Health=kit==null?rules.health:Mathf.Clamp(hp,1,kit.Life);
            Select();
            Facing=(Foe-Player).normalized;
        }

        bool Select()
        {
            float nearest=float.PositiveInfinity;
            for(int i=0;i<Mob.Length;i++)
            {
                float distance=(Mob[i].At-Player).sqrMagnitude;
                if(Mob[i].Dead || distance>=nearest) continue;
                nearest=distance; target=i;
            }
            return !float.IsInfinity(nearest);
        }

        void Damage(Hostile h,int power,float stun=0,bool frost=false)
        {
            if(h.Dead) return;
            if(Loadout!=null && (ambush>0 || rng.NextDouble()<Loadout.Crit))
            {
                power=Mathf.RoundToInt(power*Loadout.Multiplier);
                Health=Mathf.Min(Loadout.Life,Health+Loadout.Drain);
            }
            power+=(Loadout?.Ember??0)*(h.Slow>0?10:5);
            h.HP=Mathf.Max(0,h.HP-power);
            h.Flash=.09f; Contact=h.At;
            if(frost) h.Slow=2;
            if(Loadout?.Gear.Owner==Role.Engineer) Ability=Mathf.Max(0,Ability-.08f);
            if(h.Dead)
            {
                h.Tell=0;
                if(Loadout?.Gear.Owner==Role.Necromancer) Souls=Mathf.Min(3,Souls+1);
            }
            if(h.Tell<=0) h.Daze=Mathf.Max(h.Daze,stun);
        }

        Cue Release()
        {
            if(Loadout!=null && Loadout.Ranged)
            {
                var style=Loadout.Gear.Style;
                int shots=style==Style.Longbow?2:style is Style.Storm or Style.Needles?3:1;
                if(style==Style.Grimoire && Health>2)
                {
                    Health-=2;
                    companionTime=2.5f; companionPower=Loadout.Spell/2;
                    Ally=Player;
                }
                for(int n=0;n<shots;n++)
                {
                    float angle=(n-(shots-1)*.5f)*(shots==2?4:12);
                    Launch(Player,(Vector2)(Quaternion.Euler(0,0,angle)*cutDirection),Loadout.Power,false,
                        style is Style.Bolt or Style.Longbow or Style.Coil,Loadout.Gear.Element);
                }
                for(int i=0;i<Loadout.Echo;i++)
                    Launch(Player,(Vector2)(Quaternion.Euler(0,0,i==0?8:-8)*cutDirection),
                        Loadout.Power/2,false,false,Loadout.Gear.Element);
                return Cue.Fire;
            }
            if(Loadout?.Gear.Style==Style.Greatsword && Cut==3)
                Launch(Player,cutDirection,Loadout.Power,false,true,Element.Steel);
            bool heavy=Loadout?.Gear.Style==Style.Maul;
            float arc=Loadout?.Gear.Style==Style.Axe?180:heavy?116:rules.halfArc*(Cut==3?.60f:Cut==2?.85f:1);
            Cue result=Cue.None;
            foreach(var h in Mob)
            {
                Vector2 delta=h.At-Player;
                if(h.Dead || delta.magnitude>Reach || Vector2.Dot(cutDirection,delta.normalized)<Mathf.Cos(arc*Mathf.Deg2Rad)) continue;
                bool stun=Cut==3 || heavy;
                Damage(h,Loadout?.Strike(Cut)??rules.Power(Cut),stun?rules.stagger:0);
                if(stun && h.Tell<=0) h.At=Walk(h.At+cutDirection*.29f);
                if(Cut==3 && Loadout?.Gear.Style==Style.Knives) Health=Mathf.Min(Loadout.Life,Health+4);
                result=Cue.Hit;
            }
            return result;
        }

        void Launch(Vector2 from,Vector2 dir,int power,bool enemy,bool pierce,Element type)
        {
            for(int i=0;i<Shots.Length;i++)
            {
                if(Shots[i].Left>0) continue;
                Shots[i]=new Missile{At=from,Velocity=dir*(enemy?5.8f:pierce?21:15),
                    Power=power,Left=enemy?16:Reach,Enemy=enemy,Pierce=pierce,Element=type};
                return;
            }
        }

        Cue Cast()
        {
            if(Loadout==null || Ability>0 || Dash>0 || Guard>0) return Cue.None;
            Ability=Loadout.Job.Delay/(1+.15f*Loadout.Well);
            Health=Mathf.Min(Loadout.Life,Health+Loadout.Well*10);
            Pulse=Player;
            var job=Loadout.Gear.Owner;
            if(job==Role.Assassin)
            {
                Player=Walk(Vector2.MoveTowards(Player,Foe,Mathf.Clamp((Foe-Player).magnitude-1,0,6)));
                Pulse=Player;
                grace=.35f;
                ambush=.42f;
            }
            if(job is Role.Necromancer or Role.Engineer)
            {
                companionTime=5+Loadout.SkillRank*.4f;
                companionWait=.2f;
                Ally=Walk(Player+Vector2.up);
                companionPower=Loadout.Spell/2+Souls*6;
                Souls=0;
                return Cue.Cast;
            }
            if(job==Role.Ranger)
            {
                var dir=(Foe-Player).normalized;
                int spread=2+Loadout.SkillRank/2;
                for(int i=-spread;i<=spread;i++)
                    Launch(Player,(Vector2)(Quaternion.Euler(0,0,i*10)*dir),Loadout.Spell/2,false,true,Element.Steel);
                return Cue.Cast;
            }
            bool ice=job==Role.Arcanist;
            if(ice) Pulse=Foe;
            Cue cue=Cue.Cast;
            foreach(var h in Mob)
                if(!h.Dead && Vector2.Distance(h.At,Pulse)<=Loadout.Area)
                {
                    Damage(h,Loadout.Spell,ice?1.25f:.8f,ice);
                    cue|=Cue.Hit;
                }
            return cue;
        }

        Cue Hurt(int power,bool immune)
        {
            if(immune || grace>0) return Cue.None;
            Health=Mathf.Max(0,Health-Mathf.Max(1,power-(Loadout?.Armor??0)));
            if(Loadout?.Chill==true) foreach(var h in Mob) h.Slow=1.7f;
            grace=.47f;
            return Cue.Hurt;
        }

        Cue Fly(float dt,bool immune)
        {
            Cue result=Cue.None;
            for(int i=0;i<Shots.Length;i++)
            {
                ref var shot=ref Shots[i];
                if(shot.Left<=0) continue;
                var step=shot.Velocity*dt;
                shot.At+=step;
                if(Room!=null && Room.Bounds.width>0 && !Depths.Inside(Room.Bounds,shot.At))
                { shot.Left=0; continue; }
                shot.Left-=step.magnitude; shot.Distance+=step.magnitude;
                if(shot.Enemy)
                {
                    if((shot.At-Player).sqrMagnitude<.42f)
                    {
                        result|=Guard>0?Cue.Counter:Hurt(shot.Power,immune);
                        shot.Left=0;
                    }
                    continue;
                }
                for(int k=0;k<Mob.Length;k++)
                {
                    var h=Mob[k];
                    if(h.Dead || (shot.Mask&(1<<k))!=0 || (shot.At-h.At).sqrMagnitude>.58f) continue;
                    shot.Mask|=1<<k;
                    int power=shot.Power;
                    if(Loadout.Gear.Style==Style.Bow && shot.Distance>4) power=Mathf.RoundToInt(power*1.4f);
                    Damage(h,power,0,shot.Element==Element.Frost);
                    if(Loadout.Gear.Style is Style.Wand or Style.Coil)
                        foreach(var other in Mob)
                            if(other!=h && !other.Dead && Vector2.Distance(other.At,h.At)<5)
                            { Damage(other,power/2); break; }
                    if(shot.Element==Element.Fire)
                        foreach(var other in Mob)
                            if(other!=h && Vector2.Distance(other.At,h.At)<(Loadout.Gear.Style==Style.Mortar?3.5f:2)) Damage(other,power/2);
                    result|=Cue.Hit;
                    if(!shot.Pierce) { shot.Left=0; break; }
                }
            }
            return result;
        }
    }
}
