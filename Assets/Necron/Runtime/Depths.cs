using UnityEngine;
using System.Collections.Generic;

namespace Necron
{
    public sealed class Depths
    {
        public const int Pitch=30;
        public readonly RectInt[] Rooms={
            new(-9,-8,18,16),new(20,-8,20,16),new(51,-9,18,18),
            new(79,-7,22,14),new(108,-10,24,20)
        };
        public readonly RectInt[] Paths={
            new(9,-2,11,4),new(40,-2,11,4),new(69,-2,10,4),
            new(101,-2,7,4),new(132,-2,7,4)
        };
        public readonly RectInt[] Wings={new(-6,18,12,10),new(22,-30,16,14),new(55,18,10,10)};
        public readonly RectInt[] Spurs={new(-2,8,4,10),new(28,-16,4,8),new(59,9,2,9)};
        public readonly bool[] Visited=new bool[3];
        public string Label(Vector2 p,Route route)
        {
            for(int i=0;i<3;i++)
                if(Inside(Wings[i],p)) return i==0?"Treasure Room":i==1?"Challenge Room":"Secret Vault";
            for(int i=0;i<5;i++) if(Inside(Rooms[i],p)) return i==4?"Boss Room":route.All[i].Name;
            return "Passage";
        }
        public Vector2 Position { get; private set; }
        public bool Outside=>Position.x>137;
        public static bool Inside(RectInt r,Vector2 p,float pad=0)=>
            p.x>=r.xMin+pad && p.x<=r.xMax-pad && p.y>=r.yMin+pad && p.y<=r.yMax-pad;
        public bool Floor(Vector2 p)
        {
            foreach(var r in Rooms) if(Inside(r,p)) return true;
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
        readonly Transform[] gates=new Transform[5];
        readonly Depths plan=new();
        readonly System.Random rand=new(321);
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb)
        {
            int i=vertices.Count;
            vertices.AddRange(new[]{a,b,c,d});
            Color col=new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f).linear;
            col.a=rgb==0xffc35b?1:0;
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
        public Masonry(Material mat)
        {
            stone=mat;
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
            }
            for(int i=0;i<plan.Rooms.Length;i++)
            {
                var r=plan.Rooms[i];
                foreach(var t in r.allPositionsWithin)
                    Tile(t.x+.5f,t.y+.5f,i%2==0?0x46515e:0x535156);
                for(int k=0;k<4;k++)
                {
                    int n=20+i*4;
                    for(int j=0;j<n;j++)
                    {
                        float a=j*Mathf.PI*2/n,b=(j+.94f)*Mathf.PI*2/n;
                        Vector3 Rim(float angle,float radius)=>new(r.center.x+Mathf.Cos(angle)*radius,.025f,Mathf.Sin(angle)*radius);
                        float radius=2+i*.4f+k*.28f;
                        Face(Rim(a,radius),Rim(b,radius),Rim(b,radius+.064f),Rim(a,radius+.064f),k==2?0xe3b66a:0x87715a);
                    }
                }
                float x=r.xMax;
                foreach(int side in new[]{-1,1})
                {
                    Box(x,0,side*2.25f,.82f,2.7f,.82f,0x4b4a62);
                    for(int j=0;j<4;j++) Box(x,j*.85f,side*2.25f,.95f,.14f,.95f,0xbf874b);
                    Box(x,2.7f,side*2.25f,.42f,.6f,.42f,0xffc35b);
                }
                Flush("Hall "+i);
                foreach(var t in plan.Paths[i].allPositionsWithin) Tile(t.x+.5f,t.y+.5f,0x635445);
                foreach(int s in new[]{-1,1}) Box(plan.Paths[i].center.x,.03f,s*1.48f,plan.Paths[i].width,.02f,.08f,0xe4ad62);
                Flush("Bridge "+i);
                for(int j=-4;j<=4;j++) Box(x,0,j*.43f,.16f,2.1f,.14f,0xbe7843);
                Box(x,1.55f,0,.25f,.22f,4,0xffc35b);
                gates[i]=Flush("Gate "+i);
            }
        }
        public void Show(Route r)
        {
            for(int i=0;i<5;i++)
                gates[i].gameObject.SetActive(i>=r.Clears);
        }
        public void Dispose()
        {
            Object.Destroy(root);
            foreach(var m in meshes) Object.Destroy(m);
        }
    }
}
