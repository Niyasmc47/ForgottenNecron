using UnityEngine;

namespace Necron
{
    public enum Fusion { Wildfire, Conductor, Crystal, Blight }
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public readonly struct Recipe
    {
        public readonly Gift A,B;
        public readonly string Description;
        public Recipe(Gift a,Gift b,string effect) { A=a; B=b; Description=effect; }
        public static readonly Recipe[] All={
            new(Gift.Ember,Gift.Gale,"Wildfire spreads 8 damage nearby"),
            new(Gift.Spark,Gift.Rain,"Conductor arcs 10 damage across the room"),
            new(Gift.Ice,Gift.Oak,"Crystal blocks 8 damage per hit"),
            new(Gift.Shade,Gift.Venom,"Blight leaves a poison pool")
        };
    }

    public sealed partial class Duel
    {
        public Vector2 Pool { get; private set; }
        public float PoolTime { get; private set; }
        float poolTick;
        void Raw(Hostile h,int damage)
        {
            Dealt+=Mathf.Min(damage,h.HP);
            h.HP=Mathf.Max(0,h.HP-damage);
            h.Flash=.08f;
            if(h.Dead) h.Tell=0;
        }
        // Secondary hits never dispatch Damage, so cannot recurse or leech.
        void Combine(Hostile h)
        {
            if(Loadout==null) return;
            if(Loadout.Poison) h.Venom=2;
            if(Loadout.Frost) h.Slow=1.2f;
            if(Loadout.Has(Fusion.Blight)) { Pool=h.At; PoolTime=2.4f; }
            foreach(var other in Mob)
            {
                if(other==h || other.Inactive) continue;
                if(Loadout.Has(Fusion.Wildfire) && (other.At-h.At).sqrMagnitude<25) Raw(other,8);
                if(Loadout.Has(Fusion.Conductor)) Raw(other,10);
            }
        }
        void Decay(float dt)
        {
            if(PoolTime<=0) return;
            PoolTime-=dt; poolTick-=dt;
            if(poolTick>0) return;
            poolTick=.4f;
            foreach(var h in Mob)
                if(!h.Inactive && (h.At-Pool).sqrMagnitude<6.25f) Raw(h,6);
        }
    }

    public static class Loot
    {
        // Weights sum to 100. Each unlocked tier offers different trait families.
        public static Grade Roll(int roll,bool boss)
        {
            if((uint)roll>=100) throw new System.ArgumentOutOfRangeException(nameof(roll));
            int[] weights=boss?new[]{0,0,10,45,32,13}:new[]{35,28,20,12,4,1};
            for(int i=0;i<weights.Length;i++)
            {
                roll-=weights[i];
                if(roll<0) return (Grade)i;
            }
            throw new System.InvalidOperationException();
        }
        public static string Award(Ledger b,int seed,bool boss,int budget=0)
        {
            var random=new System.Random(seed);
            int roll=random.Next(100);
            if(budget>0 && random.Next(100)<Mathf.Min(80,budget*5))
                roll=Mathf.Max(roll,random.Next(100));
            var rarity=Roll(roll,boss);
            int selected=-1,count=0;
            for(int i=0;i<Weapon.All.Length;i++)
                if(b.ranks[i]<0 && Weapon.All[i].Grade==rarity && random.Next(++count)==0) selected=i;
            for(int i=0;i<Piece.All.Length;i++)
                if(b.pieces[i]<0 && Piece.All[i].Grade==rarity && random.Next(++count)==0) selected=i+100;
            if(selected<0)
            {
                b.ore++;
                return "";
            }
            if(selected>=100)
            {
                b.pieces[selected-100]=0;
                return Piece.All[selected-100].Name;
            }
            b.ranks[selected]=0;
            return Weapon.All[selected].Name;
        }
    }
}
