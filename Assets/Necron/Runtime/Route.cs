using UnityEngine;

namespace Necron
{
    public enum Kind { Husk, Hound, Seer, Sentinel, Regent, Warden, Sniper, Bulwark, Charger, Cantor, Reaper, Moth, Matron, Smith, Oracle }
    public enum Gate { Sealed, Offering, Open, Lost, Won }
    public readonly struct Spawn
    {
        public readonly Kind Kind;
        public readonly Vector2 At;
        public readonly float Delay;
        public Spawn(Kind kind,float x,float y,float delay=0) { Delay=delay; Kind=kind; At=new Vector2(x,y); }
    }

    public sealed class Chamber
    {
        public readonly string Name;
        public readonly Vector2 Entry;
        public readonly Spawn[] Wave;
        public readonly Vector2[] Pillars;
        public readonly bool Night;
        public RectInt Bounds;
        public int Shape=-1;
        public Threat Threat;
        public Trait Elite;
        public Chamber Place(RectInt bounds,Vector2 entry,int shape=-1)
        {
            Vector2 center=bounds.center;
            var wave=System.Array.ConvertAll(Wave,s=>new Spawn(s.Kind,s.At.x+center.x,s.At.y+center.y,s.Delay));
            return new Chamber(Name,entry,Night,wave,System.Array.ConvertAll(Pillars,p=>p+(shape<0?Vector2.right*center.x:center))){Bounds=bounds,Shape=shape};
        }
        public Chamber(string name,Vector2 entry,bool night,Spawn[] wave,params Vector2[] pillars)
        {
            Name=name; Entry=entry; Night=night; Wave=wave; Pillars=pillars;
        }

        public bool Visible(Vector2 from,Vector2 to)
        {
            if(Bounds.width==0) return true;
            int steps=Mathf.CeilToInt((to-from).magnitude*2);
            for(int i=1;i<steps;i++) if(!Contains(Vector2.Lerp(from,to,(float)i/steps))) return false;
            return true;
        }
        public bool Contains(Vector2 p)=>Bounds.width==0 || (Depths.Inside(Bounds,p) &&
            !Depths.Cut(Shape<0?Mathf.RoundToInt(Bounds.center.x/30):Shape,p,Bounds));
        public Vector2 Walk(Vector2 point,float radius)
        {
            foreach(var p in Pillars)
            {
                Vector2 offset=point-p;
                if(offset.sqrMagnitude<1.44f)
                    point=p+(offset==Vector2.zero?Vector2.right:offset.normalized)*1.2f;
            }
            if(Bounds.width==0) return Vector2.ClampMagnitude(point,radius);
            int id=Shape<0?Mathf.RoundToInt(Bounds.center.x/30):Shape;
            while(Depths.Cut(id,point,Bounds,.64f))
                point=Vector2.MoveTowards(point,Bounds.center,.2f);
            return new Vector2(Mathf.Clamp(point.x,Bounds.xMin+.55f,Bounds.xMax-.55f),
                Mathf.Clamp(point.y,Bounds.yMin+.55f,Bounds.yMax-.55f));
        }
    }

    public sealed class Route
    {
        public readonly int Seed,Tier;
        public readonly Threat Threat;
        public readonly Blessings Gifts=new();
        public Gift[] Choices { get; private set; }
        readonly Chamber[] rooms;
        public Chamber[] All=>rooms;
        public readonly Depths Map;
        public int Index { get; private set; }
        public int Clears { get; private set; }
        public Chamber Here => rooms[Index];
        public Gate State { get; private set; }
        public bool Final => Index==rooms.Length-1;
        public Route(int seed,bool deep=false,int tier=0,int mode=0,int depth=0,bool circuit=false)
        {
            Threat=new Threat(tier,mode,depth); Tier=tier; Seed=seed; Map=new Depths(seed,tier,circuit);
            var rng=new System.Random(seed);
            float Side()=>rng.Next(2)==0?-1:1;
            float s=Side(), t=Side();
            rooms=new[]{
                new Chamber("Pilgrim's Gate",new(-2,-2),false,new Spawn[]{new(Kind.Husk,2,2)},new Vector2(-4,3)),
                new Chamber("Split Orchard",new(0,-4),false,new Spawn[]{new(Kind.Hound,-4*s,1),new(Kind.Hound,4*s,3)},new(-3,-3),new(3,-3)),
                new Chamber("Prism Walk",new(-3*t,-3),true,new Spawn[]{new(Kind.Seer,4*t,3),new(Kind.Husk,-2*t,3)},new(0,3),new(4*t,-2)),
                new Chamber("Oath Bridge",new(0,-4),false,new Spawn[]{new(Kind.Sentinel,0,4),new(Kind.Hound,5*Side(),0)},new(-3,2),new(3,2),new(-3,-2),new(3,-2)),
                new Chamber("Crown of Hours",new(0,-4),true,new Spawn[]{new(Kind.Regent,0,3)})
            };
            if(deep)
            {
                rooms[0]=new Chamber("Watchtower",Vector2.zero,true,new Spawn[]{new(Kind.Sniper,3,-3),new(Kind.Hound,0,3)});
                rooms[2]=new Chamber("Guard Hall",Vector2.zero,false,new Spawn[]{new(Kind.Warden,0,1),new(Kind.Seer,5,-3)},new(-3,4),new(3,-4));
                rooms[4]=new Chamber("Midnight Crown",Vector2.zero,true,new Spawn[]{new(Kind.Regent,0,3),new(Kind.Sniper,5,-4)});
            }
            if(tier>0)
            {
                var guard=new Spawn(tier switch {1=>Kind.Sniper,2=>Kind.Hound,3=>Kind.Seer,_=>Kind.Reaper},5,-4);
                var boss=new Spawn(Regents.Order[tier],0,3);
                rooms[4]=new Chamber(Regents.Names[tier],Vector2.zero,tier!=3,new[]{boss,guard});
            }
            for(int i=0;i<rooms.Length;i++)
            {
                if(tier>=2 && i<4)
                {
                    rooms[i]=new Chamber(Strata.Names[tier]+"   "+(i+1),Vector2.zero,tier!=3,
                        new Spawn[]{new(Strata.Packs[tier,i],-2,3),new(Strata.Support[tier,i],5,-3)},new(-4,-3),new(3,3));
                }
                if(mode>0 && i==0)
                    rooms[i]=new Chamber("Forward guard",Vector2.zero,true,new Spawn[]{
                        new(mode>=3?Kind.Reaper:Kind.Charger,0,2),new(mode>=2?Kind.Sniper:Kind.Seer,5,-3)});
                if(mode>=2 && i==1)
                    rooms[i]=new Chamber("Stone oath",Vector2.zero,false,new Spawn[]{
                        new(Kind.Bulwark,-2,1),new(Kind.Cantor,4,3)},new(-3,-3),new(3,-3));
                var rect=Map.Rooms[i];
                var entry=circuit && i>0?Map.Door(i,true)+(Vector2)Map.Heading[i-1]:
                    new Vector2(rect.xMin+1,i==0?0:Map.Paths[i-1].center.y);
                if(circuit && i>0)
                {
                    var h=rooms[i];
                    var pack=Patrol.Expand(h.Wave,rect,i,Threat,rng);
                    rooms[i]=new Chamber(pack.Length>2?(i==2?"Ambush • ":"Patrol • ")+h.Name:h.Name,entry,h.Night,pack,new(-6,-5),new(6,5));
                }
                rooms[i]=rooms[i].Place(rect,entry,circuit?i:-1);
                rooms[i].Threat=Threat;
                rooms[i].Elite=Threat.Elite(i,0,seed);
            }
        }

        internal void FailSide()=>State=Gate.Lost;
        public bool Resolve(Outcome outcome)
        {
            if(State!=Gate.Sealed) return false;
            if(outcome==Outcome.Fallen) { State=Gate.Lost; return true; }
            if(outcome!=Outcome.Cleared) return false;
            Clears++;
            if(!Final) Choices=Gifts.Draw(Seed+Index*7919);
            State=Final?Gate.Won:Gate.Offering;
            return true;
        }
        public bool Choose(int index)
        {
            if(State!=Gate.Offering || (uint)index>=3 || !Gifts.Add(Choices[index])) return false;
            State=Gate.Open;
            return true;
        }
        public bool Cross()
        {
            if(State!=Gate.Open || Final) return false;
            Index++;
            State=Gate.Sealed;
            return true;
        }
    }
}
