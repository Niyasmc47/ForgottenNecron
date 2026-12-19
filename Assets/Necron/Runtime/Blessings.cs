using UnityEngine;

namespace Necron
{
    public enum Gift { Edge, Tempo, Oak, Gale, Echo, Ember, Well }
    public sealed class Blessings
    {
        public static readonly string[] Text={
            "+25% weapon damage", "+18% attack speed",
            "+25 health and +2 armor", "+18% walk speed",
            "Extra side shot or +0.5 m melee reach",
            "+5 fire on contact. Double on slowed foes.",
            "Skills recharge 15% faster. Heal 10 on cast."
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
                while(ranks[k]>=2 || System.Array.IndexOf(result,(Gift)k,0,i)>=0)
                    k=(k+1)%ranks.Length;
                result[i]=(Gift)k;
            }
            return result;
        }
        internal bool Add(Gift gift)
        {
            if((uint)gift>=ranks.Length || Rank(gift)>=2) return false;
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
        }
    }
}
