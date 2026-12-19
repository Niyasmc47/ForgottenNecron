using UnityEngine;

namespace Necron
{
    public enum Role { Vanguard, Ranger, Arcanist, Assassin, Necromancer, Engineer }
    public enum Grade { Common, Uncommon, Rare, Epic, Legendary, Mythic }
    public enum Style { Sword, Maul, Knives, Bow, Bolt, Staff, Fangs, Scepter, Rifle }
    public enum Element { Steel, Frost, Fire, Shock, Poison, Shadow }

    // Immutable catalog data has no per-session state.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Calling
    {
        public readonly string Skill, Description;
        public readonly int HP, Armor, First;
        public readonly float Speed, Delay;
        public Calling(int hp,int armor,float speed,int first,string skill,float delay,string description)
        {
            HP=hp; Armor=armor; Speed=speed; First=first;
            Skill=skill; Delay=delay; Description=description;
        }
        public static readonly Calling[] All={
            new(140,4,5.4f,0,"Bastion",6,"Guard counters heal 8. Stun nearby foes."),
            new(105,2,6.35f,3,"Volley",5,"+8% critical chance. Fire five piercing arrows."),
            new(90,0,5.65f,5,"White sun",7,"Spells splash. Freeze the nearest group."),
            new(98,1,7.1f,6,"Ambush",4,"Dash fuels critical hits. Leap to strike."),
            new(96,1,5.5f,7,"Soul guard",7,"Kills build souls. Summon a hunter."),
            new(118,3,5,8,"Turret",8,"Hits speed repair. Place a gun turret.")
        };
    }

    // Immutable catalog data has no per-session state.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Weapon
    {
        public readonly Style Style;
        public readonly Role Owner;
        public readonly Grade Grade;
        public readonly Element Element;
        public readonly string Name, Trait;
        public readonly int Damage;
        public readonly float Period, Reach, Crit;
        public const int Cap=8;
        public string Asset => Style.ToString();
        Weapon(Style id,Role owner,Grade grade,string name,string trait,int power,float period,float reach,float crit,Element element=Element.Steel)
        {
            Style=id; Owner=owner; Grade=grade; Name=name; Trait=trait;
            Damage=power; Period=period; Reach=reach; Crit=crit; Element=element;
        }
        public static readonly Weapon[] All={
            new(Style.Sword,Role.Vanguard,Grade.Common,"Dawn oath","Three cuts. Break staggers.",17,.425f,2.55f,.08f),
            new(Style.Maul,Role.Vanguard,Grade.Rare,"Vesper bell","Wide cleave. Every hit staggers.",32,.72f,3,.06f),
            new(Style.Knives,Role.Vanguard,Grade.Uncommon,"Ash twins","Fast thrusts. Third strike leeches 4.",11,.26f,2,.18f),
            new(Style.Bow,Role.Ranger,Grade.Common,"Willow","Arrows gain 40% beyond 4 m.",20,.46f,12,.12f),
            new(Style.Bolt,Role.Ranger,Grade.Rare,"Rime jack","Piercing bolts slow by 45%.",39,.8f,14,.1f,Element.Frost),
            new(Style.Staff,Role.Arcanist,Grade.Uncommon,"Cinder reed","Fire blooms in a 2 m radius.",29,.61f,11,.1f,Element.Fire),
            new(Style.Fangs,Role.Assassin,Grade.Common,"Thorn pair","Dash for guaranteed critical cuts.",13,.285f,2.24f,.25f,Element.Poison),
            new(Style.Scepter,Role.Necromancer,Grade.Common,"Bone key","Kills empower the next summon.",24,.49f,14,.09f,Element.Shadow),
            new(Style.Rifle,Role.Engineer,Grade.Common,"Rivet gun","Contact cools the turret skill.",14,.31f,14,.06f,Element.Shock)
        };
    }

    public sealed class Kit
    {
        public Weapon Gear { get; }
        public Calling Job => Calling.All[(int)Gear.Owner];
        public int SkillRank, RoomNumber;
        public int Life, Armor, Power, Spell, Echo, Ember, Well;
        public float Speed, Haste=1, Crit, Multiplier=1.65f;
        public Kit(int weapon)
        {
            Gear=Weapon.All[weapon];
            Life=Job.HP; Armor=Job.Armor; Speed=Job.Speed;
            Power=Gear.Damage; Spell=35;
            Crit=Gear.Crit+(Gear.Owner==Role.Ranger?.08f:0);
        }
        public int PowerAt(int rank,int level,int kills)=>Mathf.RoundToInt(Gear.Damage*(1+(level-1)*.035f+Mathf.Max(0,rank)*.13f+Mathf.Min(5,kills/10)*.04f));
        public float Area=>3.75f+.2f*SkillRank;
        public int Model=>Gear.Style switch {Style.Fangs=>2,Style.Scepter=>5,Style.Rifle=>4,_=>(int)Gear.Style};
        public bool Ranged => Model>=3;
        public float Period(int n)=>Gear.Period*(Ranged?1:n==3?1.9f:n==2?1.15f:1)/Haste;
        public int Strike(int n)=>Mathf.RoundToInt(Power*(Ranged?1:n==3?2:n==2?1.235f:1));
    }
}
