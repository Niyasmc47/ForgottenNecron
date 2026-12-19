using UnityEngine;

namespace Necron
{
    public enum Slot { Helmet, Chest, Boots, Accessory }
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Piece
    {
        public readonly Slot Slot;
        public readonly string Name, Effect;
        public readonly Grade Grade;
        Piece(Slot slot,string name,Grade grade,string effect)
        {
            Slot=slot; Name=name; Grade=grade; Effect=effect;
        }
        public static readonly Piece[] All={
            new(Slot.Helmet,"Brass guard",Grade.Common,"+1 defense per rank"),
            new(Slot.Chest,"Hearth mail",Grade.Uncommon,"+15 HP per rank"),
            new(Slot.Boots,"Road shoes",Grade.Common,"+0.3 speed per rank"),
            new(Slot.Accessory,"Sun charm",Grade.Rare,"+4 skill power per rank"),
            new(Slot.Helmet,"Hawk lens",Grade.Epic,"+4% critical chance per rank"),
            new(Slot.Chest,"Frost plate",Grade.Legendary,"Take 3 less per rank. Slows attackers."),
            new(Slot.Boots,"Mist step",Grade.Rare,"Dash recharges 8% faster per rank"),
            new(Slot.Accessory,"Night debt",Grade.Mythic,"Lose 20 HP. Heal 2 per rank on crit.")
        };
    }

    public sealed partial class Ledger
    {
        public int[] pieces={0,0,0,0,-1,-1,-1,-1};
        public int[] slots=new int[24];
        public int Worn(int id)=>slots[hero*4+(int)Piece.All[id].Slot]-1;
        public bool Wear(int id)
        {
            if((uint)id>=pieces.Length || pieces[id]<0) return false;
            slots[hero*4+(int)Piece.All[id].Slot]=Worn(id)==id?0:id+1;
            return true;
        }
        bool OutfitsValid()
        {
            if(!Range(pieces,8,-1,4) || !Range(slots,24,0,8)) return false;
            for(int i=0;i<slots.Length;i++)
            {
                int id=slots[i]-1;
                if(id>=0 && (pieces[id]<0 || (int)Piece.All[id].Slot!=i%4)) return false;
            }
            return true;
        }
        public int Limit(int id)=>2+(int)Piece.All[id].Grade/2;
        public bool Improve(int id,int expected)
        {
            if((uint)id>=pieces.Length || pieces[id]!=expected || expected<0 || expected>=Limit(id)) return false;
            int cost=20*(expected+1);
            if(coins<cost || ore<=expected) return false;
            coins-=cost; ore-=expected+1; pieces[id]++;
            return true;
        }
        void Outfit(Kit kit)
        {
            for(int i=0;i<4;i++)
            {
                int id=slots[hero*4+i]-1;
                if(id<0) continue;
                int rank=pieces[id]+1;
                switch(id)
                {
                    case 0: kit.Armor+=rank; break;
                    case 1: kit.Life+=15*rank; break;
                    case 2: kit.Speed+=.3f*rank; break;
                    case 3: kit.Spell+=4*rank; break;
                    case 4: kit.Crit+=.04f*rank; break;
                    case 5: kit.Armor+=3*rank; kit.Chill=true; break;
                    case 6: kit.DashRate+=.08f*rank; break;
                    case 7: kit.Life-=20; kit.Drain=2*rank; break;
                }
            }
        }
    }
}
