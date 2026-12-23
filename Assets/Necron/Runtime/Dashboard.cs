using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Necron
{
    sealed partial class Folio
    {
        const string Slate="152236",Rule="344358",Dim="A9BDD1",Light="F6E6C3",Sea="61D6C4";
        readonly List<Image> boxes=new();
        readonly List<Text> texts=new();
        readonly List<RawImage> art=new();
        int bx,tx,ax;
        Transform sheet;
        readonly string[] tips=new string[16],tints=new string[16];
        Text tooltip;
        int oldCoins=-1,oldOre;
        public static RawImage Icon(Transform parent,int code,float x,float y,int size,Color tint,bool face=false)
        {
            var icon=new GameObject("Atlas",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            icon.transform.SetParent(parent,false);
            icon.texture=Resources.Load<Texture2D>("Insignia");
            Stamp(icon,code,x,y,size,tint,face);
            return icon;
        }
        static void Stamp(RawImage icon,int code,float x,float y,int size,Color tint,bool face)
        {
            int tile=face?512:64;
            int px=face?code%3*512:1536+code%8*64;
            int py=face?code/3*512:code/8*64;
            icon.uvRect=new Rect((px+1)/2048f,1-(py+tile-1)/1024f,(tile-2)/2048f,(tile-2)/1024f);
            icon.rectTransform.anchoredPosition=new(x,y);
            icon.rectTransform.sizeDelta=new(size,size);
            icon.color=tint;
        }
        void Plate(int x,int y,int w,int h,string color=Slate)
        {
            if(bx==boxes.Count) boxes.Add(Box(sheet,x,y,w,h,color));
            var a=boxes[bx++];
            a.gameObject.SetActive(true);
            a.transform.SetAsLastSibling();
            a.color=C(color);
            a.rectTransform.anchoredPosition=new(x,y);
            a.rectTransform.sizeDelta=new(w,h);
        }
        void Art(int id,int x,int y,int size,string color=Gold,bool portrait=false)
        {
            if(ax==art.Count) art.Add(Icon(sheet,id,x,y,size,C(color),portrait));
            var icon=art[ax++];
            Stamp(icon,id,x,y,size,C(color),portrait);
            icon.gameObject.SetActive(true);
            icon.transform.SetAsLastSibling();
        }
        Text Say(string s,int x,int y,int w,int size=19,string color=Pale,int height=36,bool center=false)
        {
            if(tx==texts.Count) texts.Add(Label(sheet,y,size,color,w,height));
            var t=texts[tx++];
            t.gameObject.SetActive(true);
            t.transform.SetAsLastSibling();
            t.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            t.rectTransform.sizeDelta=new(w,height);
            t.rectTransform.anchoredPosition=new(x+(center?0:w*.5f),y);
            t.resizeTextMaxSize=t.fontSize=size;
            t.color=C(color); t.text=s;
            return t;
        }
        void Action(string name,int icon,int x,int y,int w=226,int h=48,string tip="",string tint="17273A")
        {
            int i=Count;
            Button(x,y,w,h);
            tips[i]=tip; tints[i]=tint;
            cards[i].transform.SetAsLastSibling();
            if(icon>=0) Art(icon,x-w/2+29,y,25,i==0?Light:Gold);
            int pad=icon<0?0:52;
            Say(name,icon<0?x:x-w/2+pad,y,w-pad-32,18,Pale,h-4,icon<0);
            if(i<9 && icon>=0) Say((i+1).ToString(),x+w/2-16,y,20,14,Dim,24,true);
        }
        void Resource(int code,string name,string count,int x,string color)
        {
            Plate(x,313,1,38,Rule);
            Art(code,x+34,314,31,color);
            Say(name,x+61,326,107,14,Dim);
            Say("<b>"+count+"</b>",x+61,304,115,21,color);
        }
        void Header(Campaign c,string name)
        {
            var b=c.Book;
            Plate(0,312,1280,96,"0F1929");
            Plate(0,264,1280,2,"655138");
            Art(29,-577,312,46);
            Say("<b>"+name+"</b>",-532,314,245,31,Light,50);
            Resource(10,"SHARDS",b.shards.ToString(),-275,"D59BFA");
            Resource(0,"COINS",b.coins.ToString(),-115,Gold);
            Resource(1,"ORE",b.ore.ToString(),55,"8DD6FF");
            Resource(2,"SKILL POINTS",b.Points.ToString(),221,Mint);
            Resource(7,((Role)b.hero).Name().ToUpper(),"Level "+b.Level,414,Light);
            string message=c.Notice;
            if(oldCoins>=0 && (oldCoins!=b.coins || oldOre!=b.ore))
                message+=$"    {b.coins-oldCoins:+#;-#;0} coins    {b.ore-oldOre:+#;-#;0} ore";
            oldCoins=b.coins;oldOre=b.ore;
            Say(message,-584,-289,1160,18,Gold);
            Plate(0,-313,1170,1,Rule);
            tooltip=Say("",-584,-335,1150,16,Dim);
        }
        void Dashboard(Campaign c)
        {
            var b=c.Book;
            var job=Calling.All[b.hero];
            var k=b.Stats(b.Held>=0?b.Held:job.First);
            Header(c,"Base");

            Action("<b>Dungeon run</b>",3,366,-206,428,76,"Choose a floor and difficulty","88512F");
            string[] links={"Inventory","Weapon forge","Ability upgrades","Change class","Equipment","Skill tree","Runes & elements","Settings","Daily & records","Boss relics"};
            for(int i=0;i<links.Length;i++)
                Action(links[i],i+4,-467,177-i*47,240,43,links[i]+"    "+(i<8?"Press "+(i+2):"Review your local progression"));
            Action("Loadout & training",12,-467,226,240,43);
            Plate(-106,-11,410,482,Rule);
            Art(b.hero,-106,24,408,"FFFFFF",true);
            Plate(-106,-193,408,116,"101B2C");
            Say("<b>"+((Role)b.hero).Name()+"</b>",-282,-166,177,29,Light,42);
            int xp=b.xp[b.hero],start=Ledger.Threshold(b.Level),end=Ledger.Threshold(b.Level+1);
            Say(b.Level==Ledger.MaxLevel?"MAX":$"{xp} / {end} XP",-75,-168,150,17,Mint,32,true);
            Plate(-106,-204,352,8,Rule);
            int fill=b.Level==Ledger.MaxLevel?352:Mathf.RoundToInt(352f*(xp-start)/(end-start));
            if(fill>0) Plate(-282+fill/2,-204,fill,8,Sea);
            Say($"Mastery   {b.ClassMastery} kills",-282,-230,350,16,Dim);
            Say("A T T R I B U T E S",152,217,411,15,Gold);
            string[] names={"Health","Defense","Power","Speed"};
            string[] values={k.Life.ToString(),k.Armor.ToString(),b.Held<0?"--":k.Power.ToString(),k.Speed.ToString("0.##")};
            for(int i=0;i<4;i++)
            {
                int x=200+i*110;
                Plate(x,147,100,88);
                Say(names[i],x,167,92,15,Dim,26,true);
                Say("<b>"+values[i]+"</b>",x,134,92,25,Light,38,true);
            }
            for(int i=0;i<2;i++)
            {
                int y=32-119*i;
                Plate(365,y,430,104);
                Art(i==0?WeaponIcon(k.Gear.Style):6,202,y,56,i==0?Gold:Sea);
                Say(i==0?"WEAPON":"ABILITY",250,y+28,310,14,Dim);
                Say("<b>"+(i==0?(b.Held<0?"Unarmed":k.Gear.Name+"   +"+b.Rank(false)):job.Skill+"   +"+b.Rank(true))+"</b>",250,y+4,311,22,Light);
                Say(i==0?(b.Held<0?"Equip an item in Inventory":k.Gear.Trait):job.Description,250,y-25,309,16,Dim,40);
            }
        }
        static int WeaponIcon(Style style)=>style switch {
            Style.Bow or Style.Longbow or Style.Bolt=>14, Style.Staff or Style.Scepter or Style.Wand or Style.Storm=>15,
            Style.Maul=>5, Style.Axe=>17,Style.Grimoire=>12,Style.Rifle or Style.Mortar or Style.Coil=>18,
            Style.Fangs or Style.Knives or Style.Needles=>6,_=>13};
        void Records(Campaign c)
        {
            Header(c,"Records");
            var b=c.Book;
            Say($"<b>{b.wins} victories</b>     {b.runs} runs",-584,215,800,27,Light);
            for(int i=0;i<6;i++)
            {
                int x=-390+i%3*390,y=100-i/3*177;
                Plate(x,y,370,151);
                Art(i,x-110,y,132,"FFFFFF",true);
                Say(((Role)i).Name(),x-26,y+29,200,24,Gold);
                Say($"{b.xp[i]} XP\n{Calling.All[i].Skill} +{b.skills[i]}",x-26,y-25,200,18,Dim,65);
            }
            Say($"Best depth   {b.depth}     Floors cleared   {b.cleared}",-575,-222,446,18,Gold);
            Action("Return to base",20,0,-222);
            Action("Daily challenge",29,375,-222,320);
            Action("Field guide",12,443,213,268,50,"Achievements, collections and bestiary");
        }
        bool Modern(Campaign c)
        {
            sheet.gameObject.SetActive(true);

            bx=tx=ax=0;
            tooltip=null;
            System.Array.Clear(tips,0,tips.Length);
            System.Array.Clear(tints,0,tints.Length);

            switch(c.Screen)
            {
                case Page.Lodge: Dashboard(c);break;
                case Page.Access: case Page.Bind: Options(c);break;
                case Page.Camp: Camp(c);break;
                case Page.Exchange: Header(c,"Trade shards"); Say("Spend 3 shards for 75 coins and 6 ore?",0,45,950,26,Gold,50,true); Action("Confirm",21,-143,-60); Action("Cancel",20,143,-60);break;
                case Page.Archive: Archive(c);break;
                case Page.Trials: Trials(c);break;
                case Page.Records: Records(c);break;
                case Page.Bag: case Page.Armor: GearPage(c);break;
                case Page.Forge: case Page.Craft: UpgradePage(c);break;
                case Page.Skills: Skills(c);break;
                default: Other(c);break;
            }
            for(int i=bx;i<boxes.Count;i++) boxes[i].gameObject.SetActive(false);
            for(int i=tx;i<texts.Count;i++) texts[i].gameObject.SetActive(false);
            for(int i=ax;i<art.Count;i++) art[i].gameObject.SetActive(false);
            Paint();
            return true;
        }
    }
}
