using UnityEngine;

namespace Necron
{
    public enum Trait { None, Swift, Armored, Chilling }
    public readonly struct Threat
    {
        public static readonly string[] Labels={"Normal","Hard","Expert","Nightmare","Abyss"};
        static readonly int[] Budget={0,2,4,7,10};
        public readonly int Points, Mode;
        public Threat(int floor,int mode,int depth=0)
        {
            Mode=mode;
            Points=floor+Budget[mode]+Mathf.Min(depth,30);
        }
        public float Delay=>Mathf.Max(.52f,.93f-.033f*Points);
        public float Tempo=>Mathf.Max(.76f,1-.02f*Points);
        public float Health=>1+Points*.049f;
        public float Power=>1.07f+.082f*Points;
        public float Speed=>Mathf.Min(1.46f,1.06f+.038f*Points);
        public Trait Elite(int hall,int slot,int seed)
        {
            if(slot!=0 || hall==4 || hall!=3 && (Points<3 || hall==0 && Points<7)) return Trait.None;
            return (Trait)(1+(uint)(seed+hall)%3);
        }
    }
}
