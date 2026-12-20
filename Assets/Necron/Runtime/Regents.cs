using UnityEngine;

namespace Necron
{
    public static class Regents
    {
        public static readonly Kind[] Order={Kind.Regent,Kind.Moth,Kind.Matron,Kind.Smith,Kind.Oracle};
        public static readonly string[] Names={"Hour Regent","Veil Moth","Spore Matron","Cinder Smith","Glass Oracle"};
        public static readonly string[] Relics={"Hourglass","Veil pin","Root heart","Cinder seal","Glass eye"};
        public static readonly string[] Effects={"Dash recharge +12%","+12% attack speed","Heal 3 on critical hits","+7 power, -12 health","+16 ability power"};
        public static readonly string[] Hints={"Guard slams. Dodge the fan.","Blink after each lane. Keep moving.","Leave the poison field.","Dodge the charge. Guard the slam.","Step between bolts. Watch the second fan."};
        public static readonly int[] Masks={5,7,8,1,6};
        public static readonly int[] Weapons={0,2,4,1,5};
        public static readonly int[] Drops={9,10,15,16,12};
        public static readonly int[] Sounds={6,4,3,7,5};
        public static readonly int[] Glyphs={28,17,22,5,10};
    }

    public sealed partial class Ledger
    {
        public bool Attune(int i)
        {
            if((uint)i>=5 || (trophies&(1<<i))==0) return false;
            attuned=attuned==i+1?0:i+1;
            return true;
        }
        public bool Salvage()
        {
            if(shards<3) return false;
            shards-=3; ore+=6; coins+=75;
            return true;
        }
        void ApplyRelic(Kit k)
        {
            switch(attuned)
            {
                case 1:k.DashRate+=.12f;break;
                case 2:k.Haste+=.12f;break;
                case 3:k.Drain+=3;break;
                case 4:k.Power+=7;k.Life-=12;break;
                case 5:k.Spell+=16;break;
            }
        }
    }
    public sealed partial class Duel
    {
        public Vector2 Cloud {get;private set;}
        public float CloudTime {get;private set;}
        float cloudTick;
        Pattern Plan(Hostile h)
        {
            int beat=h.Beat;
            return h.Kind switch {
                Kind.Moth=>beat%2==0?Pattern.Toll:Pattern.Eclipse,
                Kind.Matron=>beat%3==2?Pattern.Toll:Pattern.Eclipse,
                Kind.Smith=>beat%2==0?Pattern.Toll:Pattern.Smash,
                Kind.Oracle=>beat%3==1?Pattern.Eclipse:Pattern.Toll,
                _=>(beat%3) switch {0=>Pattern.Eclipse,1=>Pattern.Toll,_=>Pattern.Smash}};
        }
        void BossAction(Hostile h)
        {
            h.Beat++;
            bool second=h.Furious || Room.Threat.Mode>=3;
            if(h.Kind==Kind.Matron && h.Pattern==Pattern.Eclipse)
            {
                Cloud=h.Origin; CloudTime=second?3.4f:2; cloudTick=.65f;
            }
            if(h.Pattern!=Pattern.Toll) return;
            if(h.Kind==Kind.Moth)
            {
                var toward=Vector2.Perpendicular(h.Aim)*(h.Beat%4==1?1:-1);
                h.At=Walk(Player+toward*(second?4:6));
                if(!second) return;
            }
            if(h.Kind==Kind.Smith) return;
            int pairs=h.Kind==Kind.Oracle?(second?3:2):second?1:0;
            for(int i=-pairs;i<=pairs;i++)
                if(i!=0) Launch(h.At,(Vector2)(Quaternion.Euler(0,0,i*18)*h.Aim),
                    Mathf.Max(9,h.Harm/2),true,false,Element.Fire);
        }
        Cue Hazard(float dt,bool immune)
        {
            if(CloudTime<=0) return Cue.None;
            CloudTime-=dt;cloudTick-=dt;
            if(cloudTick>0 || (Player-Cloud).sqrMagnitude>5.76f) return Cue.None;
            cloudTick=.65f;
            return Hurt(13,immune);
        }
    }
}
