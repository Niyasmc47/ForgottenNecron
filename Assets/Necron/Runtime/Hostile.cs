using UnityEngine;

namespace Necron
{
    public sealed class Hostile
    {
        public readonly Kind Kind;
        public readonly int Max, Harm;
        public readonly float Speed;
        public Vector2 At, Origin, Aim;
        public int HP;
        public float Venom, Tick;
        public Element Resist=>Kind switch { Kind.Seer=>Element.Fire, Kind.Hound=>Element.Poison,
            Kind.Sentinel=>Element.Frost, Kind.Regent=>Element.Shadow,_=>Element.Steel };
        public float Blast, Tell, Rest, Daze, Slow, Flash;
        public Pattern Pattern, Next;
        public bool Boss=>Kind==Kind.Regent;
        public bool Furious=>Boss && HP*2<=Max;
        public int Beat;
        public bool Dead=>HP<=0;
        public Hostile(Spawn spawn,DuelRules rules,bool original)
        {
            Kind=spawn.Kind;
            At=spawn.At;
            (Max,Harm,Speed)=Kind switch
            {
                Kind.Regent=>(465,29,3.55f),
                Kind.Warden=>(170,24,3.7f),
                Kind.Sniper=>(86,20,3.2f),
                Kind.Hound=>(64,14,4.45f),
                Kind.Seer=>(74,17,2.6f),
                Kind.Sentinel=>(190,24,2.9f),
                _=>(original?rules.foeHealth:113,original?rules.foeDamage:20,rules.pursuit)
            };
            HP=Max;
        }
    }
    public struct Missile
    {
        public Vector2 At, Velocity;
        public float Left, Distance;
        public int Power, Mask;
        public bool Enemy, Pierce;
        public Element Element;
    }
}
