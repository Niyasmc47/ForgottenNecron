using UnityEngine;

namespace Necron
{
    public sealed class Hostile
    {
        public readonly Kind Kind;
        public readonly Trait Elite;
        public float Chant=3;
        public bool Shielded=>(Kind==Kind.Bulwark || Elite==Trait.Armored) && Rest<=0 && Daze<=0 && Tell<=0;
        public readonly int Max, Harm;
        public readonly float Speed;
        public Vector2 At, Origin, Aim;
        public int HP;
        public float Venom, Tick;
        public Element Resist=>Kind switch { Kind.Seer=>Element.Fire, Kind.Hound=>Element.Poison,
            Kind.Sentinel=>Element.Frost, Kind.Moth=>Element.Shadow, Kind.Matron=>Element.Poison,
            Kind.Smith=>Element.Fire, Kind.Oracle=>Element.Shock,
                Kind.Regent=>Element.Shadow,_=>Element.Steel };
        public float Blast, Tell, Rest, Daze, Slow, Flash;
        public Pattern Pattern, Next;
        public readonly int BossId;
        public bool Boss=>BossId>=0;
        public bool Furious=>Boss && HP*2<=Max;
        public int Beat;
        public float Reserve;
        public bool Inactive=>Reserve>0 || Dead;
        public bool Dead=>HP<=0;
        public Hostile(Spawn spawn,DuelRules rules,bool original,Threat threat=default,Trait elite=Trait.None)
        {
            Kind=spawn.Kind; BossId=System.Array.IndexOf(Regents.Order,Kind); Elite=elite;
            At=spawn.At; Reserve=spawn.Delay;
            (Max,Harm,Speed)=Kind switch
            {
                Kind.Moth=>(402,26,4.1f),
                Kind.Matron=>(483,25,2.7f),
                Kind.Smith=>(523,33,3.5f),
                Kind.Oracle=>(480,27,3.3f),
                Kind.Regent=>(465,29,3.55f),
                Kind.Bulwark=>(141,23,3.2f),
                Kind.Charger=>(98,21,3.7f),
                Kind.Cantor=>(78,13,2.7f),
                Kind.Reaper=>(78,18,5.5f),
                Kind.Warden=>(170,24,3.7f),
                Kind.Sniper=>(86,20,3.2f),
                Kind.Hound=>(64,14,4.45f),
                Kind.Seer=>(74,17,2.6f),
                Kind.Sentinel=>(190,24,2.9f),
                _=>(original?rules.foeHealth:113,original?rules.foeDamage:20,rules.pursuit)
            };
            if(!original)
            {
                Max=Mathf.RoundToInt(Max*threat.Health);
                Harm=Mathf.RoundToInt(Harm*threat.Power);
                Speed*=threat.Speed*(Elite==Trait.Swift?1.18f:1);
            }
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
