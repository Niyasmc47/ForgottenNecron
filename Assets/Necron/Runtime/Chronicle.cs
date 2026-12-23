using UnityEngine;
namespace Necron
{
    public sealed partial class Ledger
    {
        public Chronicle history=new();
    }

    public interface IResults
    {
        void Submit(int hero,int mode,int floor,int day,bool standard,int milliseconds,int depth);
    }

    [System.Serializable]
    public sealed partial class Chronicle:IResults
    {
        public bool classic;
        public int[] best=new int[180],daily=new int[12],dates=new int[12],deepest=new int[30];
        public static int Today=>int.Parse(System.DateTime.UtcNow.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture));
        public static int Seed(int day)=>unchecked(day*173+119);
        public static string Clock(int ms)=>ms==0?"—":$"{ms/60000}:{ms/1000%60:00}.{ms%1000:000}";
        static bool Check(int[] a,int n)=>a?.Length==n && System.Array.TrueForAll(a,x=>x>=0);
        public bool Valid()=>Check(best,180) && Check(daily,12) && Check(dates,12) && Check(deepest,30);
        public void Submit(int hero,int mode,int floor,int day,bool standard,int milliseconds,int depth)
        {
            int i=hero*5+mode;
            int index=i*6+floor;
            int[] times=best;
            if(day>0)
            {
                times=daily;
                index=hero*2+(standard?0:1);
                if(dates[index]!=day) { dates[index]=day; daily[index]=0; }
            }
            else if(floor==5) deepest[i]=Mathf.Max(deepest[i],depth);
            if(times[index]==0 || milliseconds<times[index]) times[index]=milliseconds;
        }
    }

    public sealed partial class Expedition
    {
        public readonly int Day;
        public readonly bool Standard;
        public float TimeElapsed;
        public int Millis=>Mathf.RoundToInt(Mathf.Clamp(TimeElapsed,.001f,1000000)*1000);
        public int Dealt,Taken,Blocks;
        Duel last;
        Kit KitForRun()=>Standard?new Ledger{hero=hero}.Stats(weapon):book.Stats(weapon);
        void Record(IResults board)
        {
            if(TimeElapsed>0) board.Submit(hero,Route.Threat.Mode,Floor,Day,Standard,Millis,book.depth);
        }
    }

    sealed partial class Folio
    {
        void Trials(Campaign c)
        {
            Header(c,"Time trials");
            var b=c.Book;
            var h=b.history;
            int i=b.hero*5+c.Filter,day=Chronicle.Today;
            Say("PERSONAL BESTS    /    "+Threat.Labels[c.Filter].ToUpper(),-574,213,550,18,Mint);
            for(int j=0;j<6;j++)
            {
                int y=150-j*56;
                Plate(-311,y,530,50);
                Art(3,-544,y,30);
                Say(Strata.Names[j]+(j==5?"   "+h.deepest[i]:""),-513,y,270);
                Say(Chronicle.Clock(h.best[i*6+j]),-226,y,173,21,Gold);
            }
            Action("Return",20,-461,-215);
            Action("Mode   "+Threat.Labels[c.Filter],16,-193,-215,267);
            Plate(312,14,548,434);
            Art(29,118,159,82);
            Say("Daily   /   "+day+" UTC",179,178,374,26,Light);
            Say("Bell Vault   •   Normal",180,137,350,18,Mint);
            Say(day%2==0?"Thin blood   •   14 HP between halls":"Restoration   •   28 HP between halls",83,78,467,19,Gold);
            Say("Race to the boss. Active time excludes menus. Standard uses a level 1 starter kit.",83,16,460,18,Dim,74);
            for(int j=0;j<2;j++)
            {
                int k=b.hero*2+j;
                Action(j==0?"Start standard":"Start with gear",j==0?3:4,210,-65-j*67,263);
                Say(h.dates[k]==day?Chronicle.Clock(h.daily[k]):"Uncleared",378,-65-j*67,182,19,Mint);
            }
            Say("Local results only   /   Unverified",85,-238,488,16,Dim);
        }
    }
}
