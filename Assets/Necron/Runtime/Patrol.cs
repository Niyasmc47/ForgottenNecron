using UnityEngine;
namespace Necron
{
    public static class Patrol
    {
        public const int Limit=8;
        static readonly Vector2Int[] Posts={new(-6,1),new(1,-6),new(7,2),new(-2,7),new(-7,5),new(4,7)};
        static readonly Kind[] Mix={Kind.Hound,Kind.Husk,Kind.Charger,Kind.Seer,Kind.Sniper,Kind.Reaper};
        public static Spawn[] Expand(Spawn[] core,RectInt size,int hall,Threat threat,System.Random dice)
        {
            int budget=(hall==4?0:hall==3?1:0)+threat.Points/2;
            int limit=size.width*size.height<550?6:Limit;
            int n=Mathf.Clamp(core.Length+budget,core.Length,hall==4?4:limit);
            var wave=new Spawn[n];
            core.CopyTo(wave,0);
            for(int i=core.Length;i<n;i++)
            {
                var p=Posts[i-core.Length];
                var kind=i==2 && hall==2?Kind.Cantor:Mix[dice.Next(threat.Points<4?2:Mix.Length)];
                float wait=hall==2 && i>=3?6:hall==1 && i>=4?3.5f:hall==4?5:0;
                wave[i]=new Spawn(kind,p.x,p.y,wait);
            }
            return wave;
        }
    }
}
