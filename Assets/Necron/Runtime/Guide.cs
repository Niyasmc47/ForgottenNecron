using UnityEngine;
using System.Collections.Generic;
namespace Necron
{
    public sealed partial class Ledger { public Guide guide=new(); }

    [System.Serializable]
    public sealed class Guide
    {
        public int[] sightings=new int[15];
        public int gifts,fusions,classes,mode,counters;
        public bool secret;
        public static readonly int[] Pages={5,4,2,2};
        public bool Valid()=>sightings?.Length==15 && System.Array.TrueForAll(sightings,x=>x>=0) &&
            (uint)gifts<4096 && (uint)fusions<16 && (uint)classes<64 && (uint)mode<5 && (uint)counters<=100000000;
        public void Observe(Duel d)
        {
            counters=Mathf.Min(100000000,counters+d.Blocks);
            foreach(var h in d.Mob)
                if(h.Reserve<=0 && sightings[(int)h.Kind]<int.MaxValue) sightings[(int)h.Kind]++;
        }
        public void Learn(Blessings powers)
        {
            for(int i=0;i<12;i++) if(powers.Rank((Gift)i)>0) gifts|=1<<i;
            for(int i=0;i<4;i++)
            {
                var r=Recipe.All[i];
                if(powers.Rank(r.A)>0 && powers.Rank(r.B)>0) fusions|=1<<i;
            }
        }
        static int Bits(int n)
        {
            int total=0;
            for(;n>0;n>>=1) total+=n&1;
            return total;
        }
        public List<(string name,int have,int goal)> Medals(Ledger b)
        {
            var rows=new List<(string,int,int)>();
            void Add(string name,int have,int goal=1)=>rows.Add((name,Mathf.Min(have,goal),goal));
            Add("Clear a dungeon",b.wins);
            for(int i=0;i<5;i++) Add("Beat "+Strata.Names[i],b.trophies>>i&1);
            for(int i=1;i<=4;i++) Add("Clear "+Threat.Labels[i]+" or higher",mode>=i?1:0);
            for(int i=0;i<6;i++) Add("Win as "+((Role)i).Name(),classes>>i&1);
            for(int i=0;i<6;i++) Add(((Role)i).Name()+" • level 5 XP",b.xp[i],Ledger.Threshold(5));
            Add("Win with every class",Bits(classes),6);
            Add("Master one weapon",Mathf.Max(b.mastery),50);
            Add("Forge a +5 weapon",Mathf.Max(b.ranks),5);
            Add("Find epic or better armor",b.pieces[4]>=0 || b.pieces[5]>=0?1:0);
            Add("Find Night debt",b.pieces[7]>=0?1:0);
            Add("Fuse two powers",Bits(fusions));
            Add("Learn every fusion",Bits(fusions),4);
            Add("Find the secret vault",secret?1:0);
            Add("Counter an attack",counters);
            Add("Counter ten attacks",counters,10);
            Add("Clear an Endless stage",b.depth);
            Add("Reach Endless 5",b.depth,5);
            Add("Beat 3 min • regular",System.Array.Exists(b.history.best,t=>t>0 && t<180000)?1:0);
            Add("Beat 2 min • regular",System.Array.Exists(b.history.best,t=>t>0 && t<120000)?1:0);
            Add("Finish a daily",System.Array.Exists(b.history.daily,t=>t>0)?1:0);
            Add("Discover all powers",Bits(gifts),12);
            Add("Collect all weapons",System.Array.FindAll(b.ranks,v=>v>=0).Length,18);
            Add("Meet all foes",System.Array.FindAll(sightings,v=>v>0).Length,15);
            return rows;
        }
    }
    sealed partial class Folio
    {
        static readonly string[] Tactics={"Guard the close slam.","Fast pursuit. Slow with ice.","Sidestep the bolt. Resists fire.",
            "Heavy slam. Resists frost.","","Move out of the eclipse.","Leave its long firing lane.",
            "Hit during windup or recovery.","Dash sideways as it charges.","Heals allies and calls reserves.","Fast melee. Keep moving."};
        void Archive(Campaign c)
        {
            var b=c.Book;
            var g=b.guide;
            var medals=g.Medals(b);
            Header(c,"Field guide");
            Action("Return",20,-492,-224,175);
            string[] titles={"Achievements","Collection","Powers","Bestiary"};
            for(int j=0;j<4;j++) Action(titles[j],new[]{29,4,6,26}[j],-438+j*291,205,276,55,"",j==c.Section?"88512F":"17273A");
            Action("Previous",-1,244,-224,155);
            Action("Next",-1,493,-224,160);
            Say($"{c.Leaf+1} / {Guide.Pages[c.Section]}",370,-224,83,18,Light,32,true);
            Say($"{medals.FindAll(m=>m.have>=m.goal).Count} of 40 earned",-341,-224,450,18,Mint);
            for(int j=0;j<8;j++)
            {
                int i=c.Leaf*8+j,x=-435+j%4*290,y=86-j/4*164;
                bool known=true;
                string title,info;
                int icon;
                if(c.Section==0)
                {
                    var m=medals[i];
                    title=m.name; known=m.have==m.goal; icon=47+i;
                    info=known?"Earned":m.have+" / "+m.goal;
                }
                else if(c.Section==1)
                {
                    if(i>=31) break;
                    if(i<18)
                    {
                        var a=Weapon.All[i]; known=b.ranks[i]>=0; title=a.Name; icon=WeaponIcon(a.Style); info=a.Owner.Name()+" • "+a.Grade;
                    }
                    else if(i<26)
                    {
                        int k=i-18; var a=Piece.All[k]; known=b.pieces[k]>=0; title=a.Name; icon=7+(int)a.Slot; info=a.Slot+" • "+a.Grade;
                    }
                    else
                    {
                        int k=i-26; known=(b.trophies>>k&1)>0; title=Regents.Relics[k]; icon=Regents.Glyphs[k]; info=Regents.Effects[k];
                    }
                }
                else if(c.Section==2)
                {
                    if(i<12) { known=(g.gifts>>i&1)>0; title=((Gift)i).ToString(); icon=6; info=Blessings.Text[i]; }
                    else
                    {
                        int k=i-12; known=(g.fusions>>k&1)>0; var r=Recipe.All[k]; title=r.A+" + "+r.B; icon=18; info=r.Description;
                    }
                }
                else
                {
                    if(i>=15) break;
                    int boss=System.Array.IndexOf(Regents.Order,(Kind)i);
                    known=g.sightings[i]>0 || boss>=0 && (b.trophies>>boss&1)>0;
                    title=(boss<0?((Kind)i).ToString():Regents.Names[boss])+"   ×"+g.sightings[i];
                    info=boss<0?Tactics[i]:Regents.Hints[boss];
                    icon=32+i;
                }
                bool hide=!known && c.Section!=0;
                Plate(x,y,275,152,known?"193448":Slate);
                if(c.Section==0)
                {
                    var m=medals[i];
                    Plate(x,y-53,216,4,Rule);
                    int w=216*m.have/m.goal;
                    if(w>0) Plate(x-108+w/2,y-53,w,4,Sea);
                }
                Art(hide?19:icon,x-95,y+26,49,known?Gold:Dim);
                Say(hide?"Unknown":title,x-61,y+26,189,18,known?Light:Dim,62);
                Say(hide?"Explore to discover":info,x-119,y-25,238,17,known?Mint:Dim,55);
            }
        }
    }
}
