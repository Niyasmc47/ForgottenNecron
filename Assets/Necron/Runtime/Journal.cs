using UnityEngine;

namespace Necron
{
    public sealed class Journal
    {
        const string Key="necron.crown.";
        [System.Serializable] class Page { public string data, check; }
        // Accidental damage detection only. No secrets or trust boundary on the client.
        static string Check(string data)
        {
            uint n=0;
            foreach(char c in data) n=unchecked(n*31+c);
            return n.ToString("X8");
        }
        public static string Pack(Ledger book)
        {
            string data=JsonUtility.ToJson(book);
            return JsonUtility.ToJson(new Page{data=data,check=Check(data)});
        }
        static Ledger Read(string raw)
        {
            if(string.IsNullOrEmpty(raw) || raw.Length>32000) return null;
            try
            {
                var page=JsonUtility.FromJson<Page>(raw);
                if(string.IsNullOrEmpty(page?.data) || page.check!=Check(page.data)) return null;
                var book=JsonUtility.FromJson<Ledger>(page.data);
                if(book==null) return null;
                if(book.version==1)
                {
                    if(book.mastery==null || book.mastery.Length==0) book.mastery=new int[6];
                    book.version=2;
                }
                if(book.version==2 || book.version==3)
                {
                    int roles=book.version==2?3:6, count=book.version==2?6:9;
                    if((uint)book.hero>=roles || book.xp?.Length!=roles || book.skills?.Length!=roles ||
                        book.equipped?.Length!=roles || book.ranks?.Length!=count || book.mastery?.Length!=count) return null;
                    var fresh=new Ledger();
                    int[] Extend(int[] old,int[] target) { old.CopyTo(target,0); return target; }
                    book.pieces=fresh.pieces; book.slots=fresh.slots;
                    book.xp=Extend(book.xp,fresh.xp);
                    book.skills=Extend(book.skills,fresh.skills);
                    book.equipped=Extend(book.equipped,fresh.equipped);
                    book.ranks=Extend(book.ranks,fresh.ranks);
                    book.mastery=Extend(book.mastery,fresh.mastery);
                    book.version=4;
                }
                if(book.version==4)
                {
                    var defaults=new Ledger();
                    book.path=defaults.path; book.runes=defaults.runes;
                    book.elements=defaults.elements; book.refinements=defaults.refinements;
                    book.version=5;
                }
                if(book.version==5)
                {
                    book.cleared=book.wins>0?1:0;
                    book.mode=book.shards=book.depth=book.trophies=book.attuned=0;
                    book.compact=false;
                    book.version=6;
                }
                if(book.version==6)
                {
                    book.history=new Chronicle();
                    book.version=7;
                }
                if(book.version==7)
                {
                    book.guide=new Guide();
                    book.packs=new int[30];
                    book.version=9;
                }
                if(book.version==9)
                {
                    book.options=new Preferences();
                    book.version=Ledger.Version;
                }
                return book.Valid()?book:null;
            }
            catch(System.ArgumentException) { return null; }
        }
        public static Ledger Recover(string first,string second)
        {
            var a=Read(first);
            var b=Read(second);
            return b!=null && (a==null || b.revision>a.revision)?b:a;
        }
        public bool ReadOnly { get; private set; }
        public string Notice { get; private set; }="";
        public Ledger Open()
        {
            string a=PlayerPrefs.GetString(Key+0),b=PlayerPrefs.GetString(Key+1);
            Ledger book=Recover(a,b);
            if(book!=null)
            {
                if(a.Length>0 && Read(a)==null || b.Length>0 && Read(b)==null)
                    Notice="Recovered from the last valid save";
                return book;
            }
            ReadOnly=a.Length+b.Length>0;
            if(ReadOnly) Notice="Unreadable saves preserved. Session only";
            book=new Ledger();
            Store(book);
            return book;
        }
        public bool Store(Ledger book)
        {
            if(ReadOnly || !book.Valid()) return false;
            try
            {
                book.revision++;
                PlayerPrefs.SetString(Key+(book.revision%2),Pack(book));
                PlayerPrefs.Save();
                return true;
            }
            catch(System.Exception e)
            {
                Debug.LogWarning(e.Message);
                Notice="Storage unavailable. Session only";
                ReadOnly=true;
                return false;
            }
        }
    }
}
