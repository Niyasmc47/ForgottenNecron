using UnityEngine;
using System.Collections.Generic;

namespace Necron
{
    public sealed partial class Depths
    {
        public const int Pitch=30;
        public readonly RectInt[] Rooms=new RectInt[5],Paths=new RectInt[5],Wings=new RectInt[3],Spurs=new RectInt[3];
        public Depths(int seed,int tier,bool circuit=false)
        {
            // Separate layout stream keeps geometry stable when reward tables change.
            var dice=new System.Random(unchecked(seed*397 ^ tier*107));
            Circuit=circuit;
            if(circuit) { Generate(dice); return; }
            for(int i=0;i<5;i++)
            {
                int half=i==0?9:(i==4?12:i==3?11:10)+dice.Next(i>=3?2:3);
                int high=(i==4?10:8)+dice.Next(3);
                int center=i==0?0:dice.Next(-2,3);
                Rooms[i]=new RectInt(Pitch*i-half,center-high,half*2,high*2);
            }
            for(int i=0;i<5;i++)
            {
                var room=Rooms[i];
                int y=tier<2?0:dice.Next(-1,2)*2;
                int end=i==4?room.xMax+8:Rooms[i+1].xMin;
                Paths[i]=new RectInt(room.xMax,y-2,end-room.xMax,4);
                if(i>=3) continue;
                bool north=dice.Next(2)==0;
                int reach=dice.Next(6,11),wide=i==2?1:2;
                int lip=north?room.yMax:room.yMin;
                int x=Pitch*i;
                Spurs[i]=new RectInt(x-wide,north?lip:lip-reach,2*wide,reach);
                int w=i==1?8:dice.Next(5,8),h=i==1?7:dice.Next(5,7);
                Wings[i]=new RectInt(x-w,north?lip+reach:lip-reach-2*h,2*w,2*h);
            }
        }
        public readonly bool[] Visited=new bool[3];
        public string Label(Vector2 p,Route route)
        {
            for(int i=0;i<3;i++)
                if(Inside(Wings[i],p)) return i==0?"Treasure Room":i==1?"Challenge Room":"Secret Vault";
            for(int i=0;i<5;i++) if(Inside(Rooms[i],p)) return i==4?"Boss Room":route.All[i].Name;
            return HasSpring && Inside(Extra[3],p)?"Healing spring":"Passage";
        }
        public Vector2 Position { get; private set; }
        public bool Outside=>Circuit?Inside(Paths[4],Position) && Vector2.Dot(Position-Door(4),Heading[4])>6:Position.x>Paths[4].xMax-2;
        public static bool Inside(RectInt r,Vector2 p,float pad=0)=>
            p.x>=r.xMin+pad && p.x<=r.xMax-pad && p.y>=r.yMin+pad && p.y<=r.yMax-pad;
        public static bool Cut(int i,Vector2 p,RectInt bounds,float pad=0)
        {
            var d=p-bounds.center;
            float x=bounds.width*.5f-Mathf.Abs(d.x), y=bounds.height*.5f-Mathf.Abs(d.y);
            return i switch {
                1=>x<3+pad && y<3+pad,
                2=>x+y<4+pad,
                3=>x<3+pad && y<2+pad,
                4=>x+y<5+pad,_=>false
            };
        }
        public bool Floor(Vector2 p)
        {
            for(int i=0;i<Rooms.Length;i++) if(Inside(Rooms[i],p)) return !Cut(i,p,Rooms[i]);
            foreach(var r in Extra) if(Inside(r,p)) return true;
            foreach(var r in Paths) if(Inside(r,p)) return true;
            foreach(var r in Wings) if(Inside(r,p)) return true;
            foreach(var r in Spurs) if(Inside(r,p)) return true;
            return false;
        }
        bool Free(Vector2 p)
        {
            const float d=.42f;
            return Floor(p+new Vector2(d,d)) && Floor(p-new Vector2(d,d))
                && Floor(p+new Vector2(-d,d)) && Floor(p+new Vector2(-d,d));
        }
        internal void Begin(Vector2 at)=>Position=at;
        public bool Walk(Vector2 delta,Route route)
        {
            if(route.State!=Gate.Open && route.State!=Gate.Won) return false;
            delta=Vector2.ClampMagnitude(delta,.35f);
            var q=Position;
            if(Free(q+Vector2.right*delta.x)) q.x+=delta.x;
            if(Free(q+Vector2.up*delta.y)) q.y+=delta.y;
            foreach(var p in route.All)
                foreach(var b in p.Pillars)
                    if((q-b).sqrMagnitude<1.44f) q=b+(q-b).normalized*1.2f;
            if(Free(q)) Position=q;
            return !route.Final && Inside(Rooms[route.Index+1],Position,.65f) && route.Cross();
        }
    }

    // Static geometry is split into local chunks for camera frustum culling.
    sealed class Masonry
    {
        readonly List<Vector3> vertices=new();
        readonly List<Color32> colors=new();
        readonly List<int> indices=new();
        readonly List<Mesh> meshes=new();
        readonly GameObject root=new("Dungeon");
        readonly Material stone;
        readonly List<GameObject> distant=new();
        public void Detail(bool enabled)
        {
            foreach(var item in distant) item.SetActive(enabled);
        }
        readonly Transform[] gates=new Transform[5];
        readonly Transform[] entries=new Transform[5];
        readonly Transform[] sideGates=new Transform[3];
        readonly Transform[] lids=new Transform[3];
        readonly Depths plan;
        readonly int tier;
        readonly System.Random rand=new(321);
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb)
        {
            int i=vertices.Count;
            vertices.AddRange(new[]{a,b,c,d});
            if(rgb==0xffc35b) rgb=Strata.Trim[tier];
            Color col=new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f).linear;
            col.a=rgb==Strata.Trim[tier]?1:0;
            for(int n=0;n<4;n++) colors.Add(col);
            indices.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
        }
        void Box(float x,float y,float z,float w,float h,float d,int rgb)
        {
            var a=new Vector3(x-w/2,y,z-d/2);
            var b=a+Vector3.forward*d;
            var c=b+Vector3.right*w;
            var e=a+Vector3.right*w;
            var u=Vector3.up*h;
            Face(a+u,b+u,c+u,e+u,rgb);
            if(h<=0) return;
            Face(a,e,e+u,a+u,rgb); Face(e,c,c+u,e+u,rgb);
            Face(c,b,b+u,c+u,rgb); Face(b,a,a+u,b+u,rgb);
        }
        Transform Flush(string name)
        {
            var m=new Mesh{name=name};
            m.SetVertices(vertices); m.SetColors(colors); m.SetTriangles(indices,0); m.RecalculateNormals();
            meshes.Add(m);
            vertices.Clear(); colors.Clear(); indices.Clear();
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(root.transform);
            go.GetComponent<MeshFilter>().sharedMesh=m;
            go.GetComponent<MeshRenderer>().sharedMaterial=stone;
            return go.transform;
        }
        void Tile(float x,float z,int tone)
        {
            Box(x,-.04f,z,1.01f,0,1.01f,0x192130);
            Box(x,0,z,.975f,0,.972f,tone+rand.Next(14)*0x010101);
            foreach(var step in Directions)
            {
                if(plan.Floor(new Vector2(x,z)+step)) continue;
                float a=x+step.x*.55f,b=z+step.y*.55f;
                float w=step.x==0?1:.34f,d=step.y==0?1:.34f;
                float h=step.y<0?.48f:1.18f;
                Box(a,-.9f,b,w,1+h,d,0x37405a);
                Box(a,h+.1f,b,w+.03f,.08f,d+.03f,0xb88950);
                if(Mathf.RoundToInt(x+z)%5!=0) continue;
                Box(a,h,b,.58f,.45f,.58f,0x776055);
                Box(a,h+.44f,b,.28f,.32f,.28f,0xffc35b);
                Box(a,h+.75f,b,.42f,.11f,.42f,0x463348);
            }
        }
        readonly Vector2[] Directions={Vector2.left,Vector2.right,Vector2.up,Vector2.down};
        void Landmark(float x,float z)
        {
            switch(tier)
            {
                case 1:
                    for(int i=0;i<3;i++) Box(x,1.5f+i*.55f,z,1.5f-i*.3f,.15f,1.5f-i*.3f,0xffc35b);
                    break;
                case 2:
                    Box(x,1,z,.42f,1.1f,.42f,0x448878);
                    Box(x,2.1f,z,2.2f,.25f,2.2f,0xffc35b);
                    Box(x,2.35f,z,1.55f,.62f,1.55f,0x8d4376);
                    Box(x,2.97f,z,.75f,.22f,.75f,0xfa9187);
                    break;
                case 3:
                    for(int j=0;j<4;j++) Box(x,1+j*.51f,z,1.3f,.45f,1.3f,0x40353b);
                    Box(x,1,z,1,2,1,0xffc35b);
                    Box(x,3,z,1.8f,.3f,1.8f,0xbf7645);
                    break;
                case 4:
                    for(int j=-1;j<=1;j++)
                    {
                        float high=j==0?3:1.6f;
                        Box(x+j*.7f,1,z,.54f,high,.54f,0x578cc1);
                        Box(x+j*.7f,high+1,z,.41f,.6f,.41f,0xffc35b);
                    }
                    break;
            }
        }
        public Masonry(Material mat,Route layout)
        {
            stone=mat; plan=layout.Map; tier=layout.Tier;
            for(int i=0;i<3;i++)
            {
                foreach(var t in plan.Spurs[i].allPositionsWithin) Tile(t.x+.5f,t.y+.5f,0x474452);
                var wing=plan.Wings[i];
                foreach(var t in wing.allPositionsWithin) Tile(t.x+.5f,t.y+.5f,i==1?0x693938:0x4c635c);
                var q=wing.center;
                for(int j=-1;j<=1;j++)
                {
                    Box(q.x+j*2,.01f,q.y,.06f,0,7,0xffc35b);
                    Box(q.x,.01f,q.y+j*2,7,0,.06f,0xbf874b);
                }
                if(i!=1)
                {
                    Box(q.x,0,q.y,2,.85f,1,0x864831);
                    for(int k=-1;k<=1;k++) Box(q.x+k*.74f,0,q.y,.18f,.96f,1.04f,0xffc35b);
                }
                Flush("Wing "+i);
                if(i!=1)
                {
                    Box(q.x,.97f,q.y,2.1f,.18f,1.07f,0xffc35b);
                    lids[i]=Flush("Treasure lid");
                }
                if(plan.Circuit)
                {
                    var delta=(wing.center-plan.Rooms[i].center).normalized;
                    sideGates[i]=Bars(wing.center-delta*(wing.width/2),delta,i==2?.5f:1);
                    continue;
                }
                float z=wing.center.y<0?wing.yMax:wing.yMin;
                for(int j=-4;j<=4;j++) Box(q.x+j*(i==2?.21f:.43f),0,z,.12f,1.6f,.14f,0xb99956);
                sideGates[i]=Flush("Side gate");
            }
            foreach(var area in plan.Extra)
            {
                foreach(var t in area.allPositionsWithin) Tile(t.x+.5f,t.y+.5f,0x366569);
                if(area.width==10) Box(area.center.x,0,area.center.y,2,.28f,2,0xffc35b);
                Flush("Branch");
            }
            for(int i=-1;i<=5;i++)
            {
                for(int j=-5;j<=5;j++)
                {
                    float x=i*27+rand.Next(-6,7),z=j*7;
                    if(plan.Floor(new Vector2(x,z))) continue;
                    float h=rand.Next(1,6);
                    Box(x,-10,z,2,h+3,2,0x434363);
                    Box(x,h-7,z,2.3f,.4f,2.3f,0xb07c4b);
                    Box(x,h-6.6f,z,.6f,.55f,.6f,0xffc35b);
                }
                distant.Add(Flush("Depth "+i).gameObject);
            }
            for(int i=0;i<plan.Rooms.Length;i++)
            {
                var r=plan.Rooms[i];
                foreach(var t in r.allPositionsWithin)
                    if(plan.Floor(new Vector2(t.x+.5f,t.y+.5f))) Tile(t.x+.5f,t.y+.5f,Strata.Floor[tier]+(i%2)*0x080808);
                for(int k=0;k<4;k++)
                {
                    int n=20+i*4;
                    for(int j=0;j<n;j++)
                    {
                        float a=j*Mathf.PI*2/n,b=(j+.94f)*Mathf.PI*2/n;
                        Vector3 Rim(float angle,float radius)=>new(r.center.x+Mathf.Cos(angle)*radius,.025f,r.center.y+Mathf.Sin(angle)*radius);
                        float radius=2+i*.4f+k*.28f;
                        Face(Rim(a,radius),Rim(b,radius),Rim(b,radius+.064f),Rim(a,radius+.064f),k==2?0xe3b66a:0x87715a);
                    }
                }
                float x=r.xMax,gateY=plan.Paths[i].center.y;
                if(!plan.Circuit) foreach(int side in new[]{-1,1})
                {
                    Box(x,0,gateY+side*2.25f,.82f,2.7f,.82f,0x4b4a62);
                    for(int j=0;j<4;j++) Box(x,j*.85f,gateY+side*2.25f,.95f,.14f,.95f,0xbf874b);
                    Box(x,2.7f,gateY+side*2.25f,.42f,.6f,.42f,0xffc35b);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    for(int n=0;n<3;n++)
                    {
                        float px=r.center.x+s*(r.width*.5f-2-n*1.5f);
                        if(Mathf.Abs(px-r.center.x)<3 || !plan.Floor(new Vector2(px,r.yMax-.5f))) continue;
                        if(tier>0) { Landmark(px,r.yMax); continue; }
                        Box(px,1.12f,r.yMax,.73f,1.75f,.85f,0x635c6a);
                        Box(px,2.84f,r.yMax,.97f,.25f,1,0xb8814e);
                        Box(px,1.65f,r.yMax-.46f,.24f,.85f,.15f,0xffc35b);
                    }
                }
                foreach(var post in layout.All[i].Pillars)
                {
                    if(tier>0) Landmark(post.x,post.y);
                    Box(post.x,0,post.y,1.26f,.66f,1.26f,0x31435c);
                    Box(post.x,.66f,post.y,1.32f,.09f,1.32f,0xdaa962);
                    Box(post.x,.75f,post.y,.5f,.34f,.5f,0xffc35b);
                }
                Flush("Hall "+i);
                foreach(var t in plan.Paths[i].allPositionsWithin) Tile(t.x+.5f,t.y+.5f,0x635445);
                if(plan.Circuit)
                {
                    var path=plan.Paths[i];
                    bool east=plan.Heading[i].x!=0;
                    foreach(int j in new[]{-1,1})
                        Box(path.center.x+(east?0:j*1.6f),.03f,path.center.y+(east?j*1.6f:0),east?path.width:.1f,.02f,east?.1f:path.height,0xffc35b);
                    Flush("Crossing");
                    gates[i]=Bars(plan.Door(i),plan.Heading[i]);
                    entries[i]=Bars(i>0?plan.Door(i,true):plan.Door(i),i>0?plan.Heading[i-1]:plan.Heading[0]);
                    continue;
                }
                foreach(int s in new[]{-1,1}) Box(plan.Paths[i].center.x,.03f,gateY+s*1.48f,plan.Paths[i].width,.02f,.08f,0xe4ad62);
                Flush("Bridge "+i);
                for(int j=-4;j<=4;j++) Box(x,0,gateY+j*.43f,.16f,2.1f,.14f,0xbe7843);
                Box(x,1.55f,gateY,.25f,.22f,4,0xffc35b);
                gates[i]=Flush("Gate "+i);
                entries[i]=Object.Instantiate(gates[i],root.transform);
                entries[i].localPosition=new Vector3(-r.width,0,i==0?0:plan.Paths[i-1].center.y-gateY);
            }
        }
        Transform Bars(Vector2 center,Vector2 direction,float scale=1)
        {
            for(int j=-4;j<=4;j++)
            {
                var p=center+Vector2.Perpendicular(direction)*(.44f*j*scale);
                Box(p.x,0,p.y,.17f,1.96f,.17f,0xcfa363);
            }
            return Flush("Portcullis");
        }
        public void Show(Route r,bool challenge=false)
        {
            for(int i=0;i<3;i++)
            {
                sideGates[i].gameObject.SetActive(i>=r.Clears || i==1 && challenge);
                if(lids[i]!=null) lids[i].gameObject.SetActive(!r.Map.Visited[i]);
            }
            for(int i=0;i<5;i++)
            {
                gates[i].gameObject.SetActive(i>=r.Clears);
                entries[i].gameObject.SetActive(i>0 && i==r.Index && r.State==Gate.Sealed);
            }
        }
        public void Dispose()
        {
            Object.Destroy(root);
            foreach(var m in meshes) Object.Destroy(m);
        }
    }
}
