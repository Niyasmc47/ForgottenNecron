using UnityEngine;

namespace Necron
{
    public enum Gift { Edge, Tempo, Oak, Gale, Echo, Ember, Well, Spark, Rain, Ice, Shade, Venom }
    public sealed class Blessings
    {
        public static readonly string[] Text={
            "+25% weapon damage", "+18% attack speed",
            "+25 health and +2 armor", "+18% walk speed",
            "Extra side shot or +0.5 m melee reach",
            "+5 fire on contact. Double on slowed foes.",
            "Skills recharge 15% faster. Heal 10 on cast.",
            "+6 skill power. Pair with Rain.", "+2 armor. Pair with Spark.",
            "Slow on hit. Pair with Oak.", "+6% critical chance. Pair with Venom.",
            "Poison on hit. Pair with Shade."
        };
        readonly int[] ranks=new int[Text.Length];
        public int Rank(Gift gift)=>ranks[(int)gift];
        public Gift[] Draw(int seed)
        {
            var rng=new System.Random(seed);
            var result=new Gift[3];
            for(int i=0;i<3;i++)
            {
                int k=rng.Next(ranks.Length);
                while(ranks[k]>=((Gift)k is Gift.Ice or Gift.Venom?1:2) || System.Array.IndexOf(result,(Gift)k,0,i)>=0)
                    k=(k+1)%ranks.Length;
                result[i]=(Gift)k;
            }
            return result;
        }
        public string Fusions(Gift? extra=null)
        {
            string text="";
            foreach(var r in Recipe.All)
                if((extra==null || extra==r.A || extra==r.B) && (Rank(r.A)>0 || extra==r.A) && (Rank(r.B)>0 || extra==r.B))
                    text+="  "+r.Description;
            return text;
        }
        public bool Add(Gift gift)
        {
            if((uint)gift>=ranks.Length || Rank(gift)>=(gift is Gift.Ice or Gift.Venom?1:2)) return false;
            ranks[(int)gift]++;
            return true;
        }
        public void Apply(Kit kit)
        {
            kit.Power=Mathf.RoundToInt(kit.Power*(1+.25f*Rank(Gift.Edge)));
            kit.Haste+=.18f*Rank(Gift.Tempo);
            kit.Life+=25*Rank(Gift.Oak);
            kit.Armor+=2*Rank(Gift.Oak);
            kit.Speed*=1+.18f*Rank(Gift.Gale);
            kit.Echo=Rank(Gift.Echo);
            kit.Ember=Rank(Gift.Ember);
            kit.Well=Rank(Gift.Well);
            kit.Spell+=6*Rank(Gift.Spark);
            kit.Armor+=2*Rank(Gift.Rain);
            kit.Crit+=.06f*Rank(Gift.Shade);
            kit.Frost=Rank(Gift.Ice)>0;
            kit.Poison=Rank(Gift.Venom)>0;
            for(int i=0;i<Recipe.All.Length;i++)
            {
                var rule=Recipe.All[i];
                if(Rank(rule.A)>0 && Rank(rule.B)>0) kit.Combos|=1<<i;
            }
            if(kit.Has(Fusion.Crystal)) kit.Armor+=8;
        }
    }
}
