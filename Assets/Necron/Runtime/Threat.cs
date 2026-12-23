using UnityEngine;

namespace Necron
{
    public enum Trait { None, Swift, Armored, Chilling }
    public readonly struct Threat
    {
        public static readonly string[] Labels={"Normal","Hard","Expert","Nightmare","Abyss"};
        static readonly int[] Budget={0,2,4,7,10};
        public readonly int Points, Mode,Rule;
        public static readonly string[] Rules={"Standard","Swift patrols","Armored guard","Frost escorts","Double bounty"};
        public static int Cycle(int depth)=>depth<=0?0:1+(depth-1)%4;
        public Threat(int floor,int mode,int depth=0)
        {
            Mode=mode;
            Rule=Cycle(depth);
            // First ten steps are linear, then one step per five stages, capped at twenty.
            int ramp=Mathf.Clamp(depth,0,10)+Mathf.Clamp(depth-10,0,50)/5;
            Points=floor+Budget[mode]+ramp;
        }
        public float Delay=>Mathf.Max(.52f,.93f-.033f*Points);
        public float Tempo=>Mathf.Max(.76f,1-.02f*Points);
        public float Health=>1+Points*.049f;
        public float Power=>1.07f+.082f*Points;
        public float Speed=>Mathf.Min(1.46f,1.06f+.038f*Points);
        public Trait Elite(int hall,int slot,int seed)
        {
            if(Rule!=0 && hall==4) return Rule==4?Trait.Swift:(Trait)Rule;
            if(Rule is >0 and <4 && hall==2) return (Trait)Rule;
            if(slot!=0 || hall==4 || hall!=3 && (Points<3 || hall==0 && Points<7)) return Trait.None;
            return (Trait)(1+(uint)(seed+hall)%3);
        }
    }
}
