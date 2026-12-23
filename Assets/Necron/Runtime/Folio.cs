using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Necron
{
    // Canvas space follows the existing 1280 by 720 Expand scaler.
    sealed partial class Folio
    {
        readonly CanvasGroup group;
        readonly Font font;
        readonly Vault vault;
        readonly Image[] nodes=new Image[6];
        readonly Image[] cards=new Image[16];


        readonly Color ink=new(.065f,.12f,.18f,.98f),selected=new(.1f,.34f,.37f);
        public int Count { get; private set; }
        int cursor;
        Vector2 last;
        const string Gold="FFD58E", Pale="E1F1F5", Mint="7DF1D4";
        static readonly string[] Rarity={"D8E0EC","96DC9A","81C5FF","CE94FE","FFA83E","FF8C95"};
        static Color C(string s) { ColorUtility.TryParseHtmlString("#"+s,out var c); return c; }
        static Image Box(Transform parent,int x,int y,int w,int h,string color)
        {
            var img=new GameObject("Inlay",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(parent,false);
            img.rectTransform.anchoredPosition=new(x,y);
            img.rectTransform.sizeDelta=new(w,h);
            img.color=C(color);
            return img;
        }
        Text Label(Transform parent,int y,int size,string color,int w,int h)
        {
            var t=new GameObject("Inscription",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(parent,false);
            t.rectTransform.sizeDelta=new(w,h);
            t.rectTransform.anchoredPosition=new(0,y);
            t.resizeTextForBestFit=true; t.resizeTextMinSize=13; t.resizeTextMaxSize=size;
            t.font=font; t.fontSize=size; t.alignment=TextAnchor.MiddleCenter;
            t.color=C(color); t.supportRichText=true;
            return t;
        }
        public Folio(Vault v)
        {
            vault=v;
            font=v.hud.health.font;
            var root=Box(v.hud.transform,0,0,5000,5000,"070B17A4");
            group=root.gameObject.AddComponent<CanvasGroup>();
            sheet=Box(root.transform,0,0,5000,5000,"0A1220").transform;
            for(int i=0;i<cards.Length;i++)
                cards[i]=Box(sheet,0,0,200,60,"102235");
        }
        void Button(int x,int y,int w,int h)
        {
            var a=cards[Count++];
            a.gameObject.SetActive(true);
            a.rectTransform.sizeDelta=new(w,h);
            a.rectTransform.anchoredPosition=new(x,y);
            a.transform.SetAsLastSibling();
        }
        public void Render(Campaign c)
        {
            Count=cursor=0;
            System.Array.Clear(nodes,0,6);
            bool play=c.Screen==Page.Fight;
            group.gameObject.SetActive(!play);
            vault.hud.health.transform.parent.gameObject.SetActive(play);
            vault.hud.prompt.transform.parent.gameObject.SetActive(play);
            if(play) { Hud(c); return; }
            group.alpha=c.Book.options.still?1:.55f;
            foreach(var img in cards) img.gameObject.SetActive(false);
            Modern(c);
        }
        readonly Text[] commands=new Text[4];
        Text activePowers,damage;
        int dealt; float ttl;
        public void Hud(Campaign campaign)
        {
            var match=vault.Match;
            if(match.Loadout==null) return;
            if(commands[0]==null)
            {
                damage=Label(vault.hud.health.transform.parent,-124,21,Gold,320,42);
                var bottom=vault.hud.mode.transform.parent;
                int[] icons={13,6,18,16};
                for(int i=0;i<4;i++)
                {
                    int x=new[]{-460,-219,223,466}[i];
                    var panel=Box(bottom,x,2,224,50,"0B172AF2").transform;
                    Icon(panel,icons[i],-85,0,30,C(i<2?Gold:Mint));
                    commands[i]=Label(panel,0,16,Pale,164,46);
                    commands[i].rectTransform.anchoredPosition=new(20,0);
                }
                var panel2=Box(vault.hud.health.transform.parent,-427,-56,318,32,"101929DD").transform;
                activePowers=Label(panel2,0,15,Mint,309,30);
                vault.hud.mode.rectTransform.sizeDelta=new(198,48);
            }
            dealt=match.Dealt; ttl=0; damage.text="";
            bool roam=campaign.Exploring;
            foreach(var t in commands) t.transform.parent.gameObject.SetActive(!roam);
            var kit=match.Loadout;
            var prefs=campaign.Book.options;
            commands[0].text=prefs.At(0)+"    "+kit.Gear.Name;
            commands[1].text=prefs.At(1)+"    "+kit.Job.Skill+(kit.Gear.Owner==Role.Necromancer?"   "+match.Souls:"");
            string powers="";
            for(int i=0;i<Blessings.Text.Length;i++)
            {
                int rank=campaign.Run.Route.Gifts.Rank((Gift)i);
                if(rank>0) powers+=$"{(Gift)i} +{rank}   ";
            }
            activePowers.text="F"+(campaign.Run.Floor+1)+"    "+(powers==""?Strata.Names[campaign.Run.Floor]:powers);
        }
        public void Timers(Duel d)
        {
            if(commands[0]==null || d.Loadout==null) return;
            if(vault.Game.Book.options.numbers && d.Dealt>dealt)
            {
                damage.text=(d.Dealt-dealt)+" damage";
                ttl=.44f;
            }
            dealt=d.Dealt;
            if((ttl-=Time.deltaTime)<=0) damage.text="";
            commands[1].color=d.Ability>0?Color.gray:Color.white;
            commands[2].text=d.Cooldown>0?$"Dash   {d.Cooldown:0.0}s":vault.Game.Book.options.At(2)+"    Dash";
            commands[3].text=d.GuardWait>0?$"Guard   {d.GuardWait:0.0}s":vault.Game.Book.options.At(3)+"    Guard";
            if(d.Loadout.Gear.Owner==Role.Necromancer)
                commands[1].text=vault.Game.Book.options.At(1)+"   Soul guard    "+d.Souls;
        }
        void Paint()
        {
            for(int i=0;i<Count;i++) cards[i].color=i==cursor?(tints[i]=="88512F"?C("B66B2C"):selected):tints[i]!=null?C(tints[i]):ink;
            if(tooltip!=null) tooltip.text=string.IsNullOrEmpty(tips[cursor])?"Arrows to navigate       Enter to select       Esc to go back":tips[cursor];
        }
        public int Input(Keyboard k,Mouse m)
        {
            group.alpha=Mathf.Min(1,group.alpha+Time.unscaledDeltaTime*5);
            int old=cursor;
            if(k.rightArrowKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) cursor=(cursor+1)%Count;
            if(k.leftArrowKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) cursor=(cursor+Count-1)%Count;
            if(m!=null)
            {
                var point=m.position.ReadValue();
                bool click=m.leftButton.wasPressedThisFrame;
                if(click && nodes[0]!=null)
                    for(int i=0;i<6;i++)
                        if(RectTransformUtility.RectangleContainsScreenPoint(nodes[i].rectTransform,point))
                        {
                            int side=i<3?-1:1;
                            if(vault.Game.Book.path[vault.Game.Book.hero]*side==i%3) return i/3;
                            tooltip.text="Learn the previous node first. Reset to change specialization.";
                            return -1;
                        }
                if(point!=last || click)
                    for(int i=0;i<Count;i++)
                        if(RectTransformUtility.RectangleContainsScreenPoint(cards[i].rectTransform,point))
                        {
                            cursor=i;
                            if(click) return i;
                        }
                last=point;
            }
            if(old!=cursor) Paint();
            for(int i=0;i<Mathf.Min(Count,9);i++)
                if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame) return i;
            return k.enterKey.wasPressedThisFrame?cursor:-1;
        }
    }
}
