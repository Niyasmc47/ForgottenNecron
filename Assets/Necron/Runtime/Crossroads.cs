using UnityEngine;
namespace Necron
{
    public sealed partial class Depths
    {
        public readonly bool Circuit;
        public readonly Vector2Int[] Heading=new Vector2Int[5];
        public RectInt[] Extra=System.Array.Empty<RectInt>();
        public bool Rested;
        public bool HasSpring=>Extra.Length==4;
        public int North,Turn;
        public Vector2 Project(Vector2 p)=>Circuit?
            new Vector2((p.x-36)*1.23f,8+(p.y-19*North)*.89f):new Vector2((p.x/30-2)*47,10+p.y*1.48f);
        public string Direction(int i)=>!Circuit?"East":Heading[i].x>0?"East":Heading[i].x<0?"West":Heading[i].y>0?"North":"South";
        public Vector2 Door(int i,bool enter=false)
        {
            var r=Rooms[i];
            var d=enter?-Heading[i-1]:Heading[i];
            return r.center+new Vector2(d.x*r.width*.5f,d.y*r.height*.5f);
        }
        static RectInt Span(Vector2 a,Vector2 b,int radius=2)
        {
            int x=(int)Mathf.Min(a.x,b.x),y=(int)Mathf.Min(a.y,b.y);
            int w=(int)Mathf.Abs(a.x-b.x),h=(int)Mathf.Abs(a.y-b.y);
            return w==0?new(x-radius,y,2*radius,h):new(x,y-radius,w,2*radius);
        }
        void Generate(System.Random dice)
        {
            North=dice.Next(2)*2-1; Turn=dice.Next(2)*2-1;
            Heading[0]=Vector2Int.right;
            Heading[1]=Vector2Int.up*North;
            Heading[2]=Vector2Int.right*Turn;
            Heading[3]=Vector2Int.up*North;
            Heading[4]=Vector2Int.right*(dice.Next(2)*2-1);
            Vector2Int c=Vector2Int.zero;
            for(int i=0;i<5;i++)
            {
                int x=i==0?9:dice.Next(11,15),y=dice.Next(10,14);
                if(i==4) { x=15; y=14; }
                Rooms[i]=new(c.x-x,c.y-y,2*x,2*y);
                c+=Heading[i]*36;
            }
            for(int i=0;i<5;i++)
                Paths[i]=Span(Door(i),i==4?Door(i)+8*(Vector2)Heading[i]:Door(i+1,true));
            for(int i=0;i<3;i++)
            {
                var r=Rooms[i];
                var d=i==2?Vector2.left*Turn:Vector2.down*North;
                var center=r.center+d*(i==2?30:28);
                int half=i==1?8:6;
                Wings[i]=new((int)center.x-half,(int)center.y-half,2*half,2*half);
                Spurs[i]=Span(r.center+d*(i==2?r.width/2:r.height/2),center-d*half,i==2?1:2);
            }
            // The first chest offers a second route to the first bridge junction.
            int z=-28*North;
            Extra=new RectInt[dice.Next(3)==0?4:2];
            Extra[0]=new(6,z-2,14,4);
            Extra[1]=new(16,North>0?z+2:2,4,24);
            if(HasSpring)
            {
                var h=Rooms[3];
                var d=Vector2.right*Turn;
                var spring=h.center+d*27;
                Extra[2]=Span(h.center+d*(h.width/2),spring-d*5);
                Extra[3]=new((int)spring.x-5,(int)spring.y-5,10,10);
            }
        }
    }
}
