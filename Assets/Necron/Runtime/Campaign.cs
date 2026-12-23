using UnityEngine;
using UnityEngine.InputSystem;

namespace Necron
{
    public enum Page { Title, Roles, Lodge, Bag, Forge, Fight, Pause, Draft, End, Quit, Armor, Skills, Craft, Dungeons, Records, Relics, Trials, Archive, Camp, Exchange, Access, Bind }
    public sealed partial class Campaign
    {
        readonly Vault vault;
        Journal journal;
        readonly Folio ui;
        public Ledger Book { get; private set; }
        public Page Screen { get; private set; }
        public Expedition Run { get; private set; }
        public int Selected { get; private set; }
        public bool Exploring=>Run!=null && !Run.Challenge && (Run.Route.State is Gate.Open or Gate.Won);
        public int Shelf { get; private set; }
        public bool Classic=>Book.history.classic;
        public int Filter,Section,Leaf;
        public string Query="";
        public bool Searching;
        public bool ClassOnly {get;private set;}
        public bool ByGrade {get;private set;}
        public int[] Items {get;private set;}
        void Catalog(bool reset)
        {
            if(reset) { ClassOnly=false; ByGrade=Searching=false; Query=""; }
            var list=new System.Collections.Generic.List<int>();
            for(int i=0;i<Weapon.All.Length;i++)
                if((!ClassOnly || (int)Weapon.All[i].Owner==Book.hero) &&
                    Weapon.All[i].Name.IndexOf(Query,System.StringComparison.OrdinalIgnoreCase)>=0) list.Add(i);
            if(list.Count==0) { Go(Page.Bag,"No matches. Showing previous results"); return; }
            if(ByGrade) list.Sort((a,b)=>Weapon.All[a].Grade==Weapon.All[b].Grade?a-b:Weapon.All[b].Grade.CompareTo(Weapon.All[a].Grade));
            list=System.Linq.Enumerable.ToList(System.Linq.Enumerable.OrderByDescending(list,Book.Starred));
            Items=list.ToArray();
            int index=list.IndexOf(Selected);
            if(index<0) { index=0; Selected=Items[0]; }
            Shelf=index/6*6;
            Go(Page.Bag);
        }
        public bool Skill { get; private set; }
        int expected;
        public string Notice { get; private set; }="";
        VaultMix Mix=>vault.mix;

        public Campaign(Vault v,Ledger session=null)
        {
            vault=v;
            if(session==null) journal=new Journal();
            Book=session??journal.Open();
            Mix.Load(Book);
            ui=new Folio(v);
            Go(Page.Title);
        }
        #if UNITY_EDITOR
        public void UseSession(Ledger session)
        {
            Run=null; journal=null; Book=session; Go(Page.Title);
        }
        #endif
        public void Save()
        {
            Book.gains=new[]{Mix.master,Mix.score,Mix.room,Mix.sfx};
            Book.muted=Mix.Muted;
            journal?.Store(Book);
        }
        void Go(Page page,string message="")
        {
            Screen=page;
            Notice=journal!=null && journal.Notice!=""?journal.Notice:message;
            ui.Render(this);
        }
        public void Pause()
        {
            if(Screen!=Page.Fight || vault.Match.Finished && !Exploring) return;
            vault.SetPaused(true);
            Go(Page.Pause);
        }
        void Enter()
        {
            vault.StartRoom(Run.Enter(vault.rules));
            Mix.Play(vault.tones[7]);
            Mix.music.pitch=Run.Route.Final?1.12f:1;
            Go(Page.Fight);
        }
        public void Results()
        {
            if(Screen!=Page.Fight || !Run.Settle()) return;
            Save();
            Mix.music.pitch=1;
            Go(Run.Route.State==Gate.Offering?Page.Draft:Exploring?Page.Fight:Page.End);
        }
        public void Travel(Vector2 delta)
        {
            if(Screen!=Page.Fight || !Exploring) return;
            if(Run.Travel(delta)) Enter();
            else if(Run.Route.Map.Outside) Go(Page.End);
            else
            {
                Run.Visit(vault.rules);
                if(Run.Challenge) { vault.StartRoom(Run.Battle); ui.Hud(this); }
                if(Run.SidePaid) { Mix.Play(vault.tones[8]); Save(); }
            }
        }

        void Forge(bool ability)
        {
            Skill=ability;
            expected=Book.Rank(Skill);
            Go(Page.Forge);
        }
        public void Pick(int n)
        {
            if(n<0 || n>=ui.Count) return;
            Mix.Activate();
            Mix.Menu();
            switch(Screen)
            {
                case Page.Title: Go(Page.Roles); break;
                case Page.Roles:
                    Book.hero=n;
                    Save();
                    Go(Page.Lodge);
                    break;
                case Page.Lodge:
                    switch(n)
                    {
                        case 0:
                            if(Book.Held<0) { Go(Page.Lodge,"Equip a weapon in Inventory first"); break; }
                            Go(Page.Dungeons);
                            break;
                        case 1:
                            Selected=Book.Held<0?Calling.All[Book.hero].First:Book.Held;
                            Catalog(true);
                            break;
                        case 2: if(Book.Held>=0) Forge(false); else Go(Page.Lodge,"Equip a weapon first"); break;
                        case 3: Forge(true); break;
                        case 4: Go(Page.Roles); break;
                        case 5: Selected=0; Go(Page.Armor); break;
                        case 6: Go(Page.Skills); break;
                        case 11: Go(Page.Camp); break;
                        case 10: Go(Page.Relics); break;
                        case 9: Go(Page.Records); break;
                        case 8: Go(Page.Pause); break;
                        case 7: if(Book.Held>=0) Go(Page.Craft); else Go(Page.Lodge,"Equip a weapon first"); break;
                    }
                    break;
                case Page.Camp:
                    if(n==0) { Go(Page.Lodge); break; }
                    if(n==1) { Book.coach=!Book.coach; if(Book.coach) Book.lesson=0; Save(); Go(Page.Camp); break; }
                    bool success=n==2?Book.StorePack():Book.RestorePack();
                    if(success) Save();
                    Go(Page.Camp,success?(n==2?"Class loadout saved":"Loadout equipped"):"Equip a weapon and save a set first");
                    break;
                case Page.Exchange:
                    if(n==1) { Go(Page.Relics); break; }
                    bool traded=Book.Salvage();
                    if(traded) Save();
                    Go(Page.Relics,traded?"Trade complete":"Need three shards");
                    break;
                case Page.Relics:
                    if(n==6) { Go(Page.Lodge); break; }
                    if(n==5) { Go(Page.Exchange); break; }
                    bool changed=Book.Attune(n);
                    if(changed) Save();
                    Go(Page.Relics,changed?"Saved":n==5?"Need three shards":"Defeat this boss first");
                    break;
                case Page.Records:
                    if(n==0) Go(Page.Lodge);
                    if(n==1) { Filter=Book.mode; Go(Page.Trials); }
                    if(n==2) { Section=Leaf=0; Go(Page.Archive); }
                    break;
                case Page.Archive:
                    if(n==0) { Go(Page.Records); break; }
                    if(n<=4) { Section=n-1; Leaf=0; }
                    else Leaf=(Leaf+(n==5?Guide.Pages[Section]-1:1))%Guide.Pages[Section];
                    Go(Page.Archive);
                    break;
                case Page.Trials:
                    if(n==0) { Go(Page.Records); break; }
                    if(n==1) { Filter=(Filter+1)%5; Go(Page.Trials); break; }
                    if(n==3 && Book.Held<0) { Go(Page.Trials,"Equip a weapon first"); break; }
                    int day=Chronicle.Today;
                    Run=new Expedition(Book,Chronicle.Seed(day),0,true,day,n==2);
                    Save(); Enter();
                    break;
                case Page.Dungeons:
                    if(n==5) { Go(Page.Lodge); break; }
                    if(n==6)
                    {
                        Book.mode=(Book.mode+1)%(Book.OpenMode+1);
                        Save(); Go(Page.Dungeons,Book.OpenMode==0?"Win a run to unlock Hard":"Difficulty saved");
                        break;
                    }
                    if(n==8) { Book.history.classic=!Classic; Save(); Go(Page.Dungeons); break; }
                    if(n==7) n=5;
                    if(!Book.CanVisit(n)) { Go(Page.Dungeons,"Clear the previous floor first"); break; }
                    Run=new Expedition(Book,System.Environment.TickCount,n,!Classic);
                    Save();
                    Enter();
                    break;
                case Page.Bag:
                    if(n<6) { if(Shelf+n>=Items.Length) return; Selected=Items[Shelf+n]; Go(Page.Bag); }
                    if(n==6)
                    {
                        bool ok=Book.Equip(Selected==Book.Held?-1:Selected);
                        if(ok) Save();
                        Go(Page.Bag,ok?"Loadout saved":"Requires ownership and a compatible class");
                    }
                    if(n==7) Go(Page.Lodge);
                    if(n==8) { Shelf=Shelf+6>=Items.Length?0:Shelf+6; Selected=Items[Shelf]; Go(Page.Bag); }
                    if(n==11) { Book.stars^=1<<Selected; Save(); Catalog(false); }
                    if(n==12) { Searching=true; Query=""; Catalog(false); }
                    if(n==9) { Query=""; ClassOnly=!ClassOnly; Catalog(false); }
                    if(n==10) { ByGrade=!ByGrade; Catalog(false); }
                    break;
                case Page.Armor:
                    if(n<8) { Selected=n; Go(Page.Armor); }
                    if(n==8) { bool ok=Book.Wear(Selected); Save(); Go(Page.Armor,ok?"Equipment saved":"Item locked"); }
                    if(n==9)
                    {
                        bool ok=Book.Improve(Selected,Book.pieces[Selected]);
                        Save(); Go(Page.Armor,ok?"Item upgraded":"Check materials, ownership and rank cap");
                    }
                    if(n==10) Go(Page.Lodge);
                    break;
                case Page.Skills:
                    if(n==3) { Go(Page.Lodge); break; }
                    bool learned=Book.Train(n==0?-1:n==1?1:0);
                    Save(); Go(Page.Skills,learned?"Skills saved":"Need a point or reset the other branch");
                    break;
                case Page.Craft:
                    if(n==8) { Go(Page.Lodge); break; }
                    bool made=Book.Craft(n);
                    Save(); Go(Page.Craft,made?"Weapon updated":"Check price, rank or duplicate effect");
                    break;
                case Page.Forge:
                    if(n==1) { Go(Page.Lodge); break; }
                    bool paid=Book.Upgrade(Skill,expected);
                    if(paid) { Save(); Mix.Play(vault.tones[8]); }
                    Go(Page.Lodge,paid?"Upgrade forged":expected>=(Skill?Ledger.SkillCap:Weapon.Cap)?"Maximum rank":"Not enough coins or ore");
                    break;
                case Page.Draft: if(Run.Cross(n)) { if(Book.coach) Book.lesson|=32; Save(); Go(Page.Fight); } break;
                case Page.End: Run=null; Go(Page.Lodge); break;
                case Page.Access: Access(n); break;
                case Page.Bind:
                    if(n==0) { Go(Page.Access); break; }
                    if(n==9) { Book.options.keys=Preferences.Defaults(); Save(); Go(Page.Bind); break; }
                    binding=n-1;
                    Go(Page.Bind,"Press a letter or Space • Esc cancels");
                    break;
                case Page.Pause:
                    if(n==13) { Go(Page.Access); break; }
                    if(n==0) { vault.SetPaused(false); Go(Run==null?Page.Lodge:Page.Fight); break; }
                    if(n==1) { Go(Run==null?Page.Title:Page.Quit); break; }
                    if(n==2) Mix.Mute();
                    if(n==3) { Book.reduced=!Book.reduced; vault.Detail(!Book.reduced); }
                    if(n==12) Book.compact=!Book.compact;
                    else if(n>=4) Mix.Adjust((n-4)/2,n%2==0?-.1f:.1f);
                    Save(); Go(Page.Pause);
                    break;
                case Page.Quit:
                    if(n==1) { Go(Page.Pause); break; }
                    Run=null; Mix.music.pitch=1;
                    vault.SetPaused(false); Go(Page.Lodge,"Returned with settled rewards");
                    break;
            }
        }
        public bool Tick(Keyboard keys,Mouse mouse)
        {
            if(binding>=0) { Bind(keys); return true; }
            if(Searching)
            {
                if(keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)
                {
                    Searching=false;
                    if(keys.escapeKey.wasPressedThisFrame) Query="";
                }
                else if(keys.backspaceKey.wasPressedThisFrame && Query.Length>0) Query=Query[..^1];
                else
                {
                    string old=Query;
                    for(int i=0;i<26 && Query.Length<16;i++)
                        if(keys[(Key)((int)Key.A+i)].wasPressedThisFrame) Query+=(char)('a'+i);
                    if(keys.spaceKey.wasPressedThisFrame && Query.Length<16) Query+=" ";
                    if(old==Query) return true;
                }
                Catalog(false);
                return true;
            }
            if(keys.escapeKey.wasPressedThisFrame || keys.pKey.wasPressedThisFrame)
            {
                if(Screen==Page.Fight) Pause();
                else if(Screen==Page.Pause) Pick(0);
                else if(Screen==Page.Bind) Go(Page.Access);
                else if(Screen==Page.Access) Go(Page.Pause);
                else if(Screen is Page.Archive or Page.Trials) Go(Page.Records);
                else if(Screen==Page.Exchange) Go(Page.Relics);
                else if(Screen is Page.Camp or Page.Skills or Page.Craft or Page.Dungeons or Page.Records or Page.Relics) Go(Page.Lodge);
                else if(Screen==Page.Armor) Pick(10);
                else if(Screen==Page.Bag) Pick(7);
                else if(Screen==Page.Forge || Screen==Page.Quit) Pick(1);
                return true;
            }
            if(Screen==Page.Fight) { ui.Timers(vault.Match); return false; }
            int action=ui.Input(keys,mouse);
            if(action>=0) Pick(action);
            return true;
        }
    }
}
