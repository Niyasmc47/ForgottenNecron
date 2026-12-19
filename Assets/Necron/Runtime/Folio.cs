using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Necron
{
    // Canvas space follows the existing 1280 by 720 Expand scaler.
    sealed class Folio
    {
        readonly CanvasGroup group;
        readonly Font font;
        readonly Vault vault;
        readonly Image[] cards=new Image[12];
        readonly Text[] labels=new Text[12];
        readonly Text title,sub,details,foot,note;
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
            var plate=Box(root.transform,0,0,990,582,"091221F5").transform;
            Box(plate,0,290,990,3,"D7AF6C");
            Box(plate,0,-290,990,2,"99784A");
            Box(plate,0,147,842,1,"445064");
            Box(plate,0,-209,842,1,"445064");
            title=Label(plate,217,42,Gold,970,68);
            sub=Label(plate,166,18,Mint,950,36);
            details=Label(plate,92,20,Pale,944,110);
            note=Label(plate,-228,17,Gold,940,32);
            foot=Label(plate,-262,15,"A5BDCE",940,32);
            foot.text="ARROWS   Navigate       ENTER   Select       NUMBER   Shortcut       CLICK   Select";
            for(int i=0;i<cards.Length;i++)
            {
                cards[i]=Box(plate,0,0,200,60,"102235");
                labels[i]=Label(cards[i].transform,0,18,Pale,190,52);
            }
        }
        void Button(string text,int x,int y,int w=250,int h=57)
        {
            int i=Count++;
            cards[i].gameObject.SetActive(true);
            cards[i].rectTransform.sizeDelta=new(w,h);
            cards[i].rectTransform.anchoredPosition=new(x,y);
            labels[i].rectTransform.sizeDelta=new(w-10,h-4);
            labels[i].text=(i<9?$"<color=#{Gold}>{i+1}   </color>":"")+text;
        }
        static string Item(Ledger b,int i)
        {
            var w=Weapon.All[i];
            return $"<color=#{Rarity[(int)w.Grade]}>{w.Name}</color>"+(b.ranks[i]<0?"   /   locked":$"   +{b.ranks[i]}");
        }
        static string Info(Ledger b,int i)
        {
            var w=Weapon.All[i];
            var kit=b.Stats(i)??new Kit(i);
            return $"{w.Owner.Name()}    /    {w.Grade}    /    {kit.Element}    /    {kit.Power} power    /    {kit.Period(1):0.00}s    /    {w.Reach:0.#} m    /    {kit.Crit*100:0}% crit";
        }
        public void Render(Campaign c)
        {
            Count=cursor=0;
            bool play=c.Screen==Page.Fight;
            group.gameObject.SetActive(!play);
            vault.hud.health.transform.parent.gameObject.SetActive(play);
            vault.hud.prompt.transform.parent.gameObject.SetActive(play);
            if(play) return;
            group.alpha=.55f;
            foreach(var img in cards) img.gameObject.SetActive(false);
            var b=c.Book;
            var run=c.Run;
            var job=Calling.All[b.hero];
            string skill=job.Skill+"  +"+b.skills[b.hero];
            string weapon=b.Held<0?"Unarmed":Item(b,b.Held);
            sub.text=$"{((Role)b.hero).Name()}    /    LV {b.Level}       {b.coins} COINS     {b.ore} ORE       {b.wins} CLEARS";
            note.text=c.Notice;
            switch(c.Screen)
            {
                case Page.Title:
                    title.text="F O R G O T T E N   N E C R O N";
                    sub.text="T H E    B E L L    V A U L T";
                    details.text="Five thresholds. One broken oath.\nSilence the Hour Regent before the last bell.";
                    Button("Enter the base",0,-62,390,72);
                    if(note.text=="") note.text=$"Local chronicle   /   {b.runs} runs   /   {b.wins} victories";
                    break;
                case Page.Roles:
                    title.text="Choose your class";
                    sub.text="Base health shown   /   Each class keeps its own experience, equipment and skill rank";
                    details.text="J   Attack      /      F   Signature skill      /      E   Timed ward";
                    for(int i=0;i<6;i++)
                    {
                        var r=Calling.All[i];
                        Button($"<b>{((Role)i).Name()}</b>    {r.HP} HP\n<color=#{Gold}>{r.Skill}</color>\n{r.Description}",(i%3-1)*307,-16-i/3*124,299,116);
                    }
                    break;
                case Page.Lodge:
                    title.text="Base";
                    string xp=b.Level==Ledger.MaxLevel?"MAX":$"{b.xp[b.hero]} / {Ledger.Threshold(b.Level+1)} XP";
                    details.text=$"{weapon}       /       {skill}       /       {xp}\n{job.Description}";
                    Button("Dungeon Run",-300,-3,288);
                    Button("Inventory",0,-3,288); Button("Forge weapon",300,-3,288);
                    Button("Improve skill",-300,-80,288); Button("Change class",0,-80,288); Button("Armor and accessories",300,-80,288);
                    Button("Skill tree",-300,-150,288); Button("Runes and elements",0,-150,288); Button("Settings",300,-150,288);
                    if(note.text=="") note.text=$"Class mastery   {b.ClassMastery} kills    /    {b.Points} skill points available";
                    break;
                case Page.Dungeons:
                    title.text="Choose dungeon";
                    details.text="Travel east through five halls. Explore side paths for treasure and a challenge.\nT   Treasure       !   Challenge       B   Boss       White dot   You";
                    Button("Bell Vault\nStandard enemies",-224,-22,424,90);
                    Button(b.wins>0?"Night Vault\nNew enemies and bonus loot":"Night Vault\nLocked until your first clear",224,-22,424,90);
                    Button("Return",0,-145);
                    break;
                case Page.Bag:
                    title.text="Inventory";
                    var w=Weapon.All[c.Selected];
                    details.text=Info(b,c.Selected)+"\n"+w.Trait+"   Mastery "+b.mastery[c.Selected]+
                        "\nEquipped   "+weapon+(b.Held<0?"":"   /   "+b.Stats(b.Held).Power+" power");
                    for(int i=0;i<6;i++)
                        Button((c.Shelf+i==c.Selected?"> ":"")+Item(b,c.Shelf+i),(i%3-1)*302,1-i/3*66,292);
                    Button(c.Selected==b.Held?"Unequip":"Equip",-300,-152); Button("Return",0,-152);
                    Button($"Next page   {c.Shelf/6+1} / 3",300,-152);
                    break;
                case Page.Armor:
                    title.text="Armor and accessories";
                    int pick=c.Selected, worn=b.Worn(pick), next=b.pieces[pick]+1;
                    var piece=Piece.All[pick];
                    details.text=$"{piece.Slot}    /    {piece.Grade}    /    {piece.Effect}\nWorn    "+(worn<0?"None":Piece.All[worn].Name+"   +"+b.pieces[worn]);
                    for(int i=0;i<8;i++)
                    {
                        var it=Piece.All[i];
                        Button($"<color=#{Rarity[(int)it.Grade]}>{it.Name}</color>\n"+(b.pieces[i]<0?"Locked":(b.Worn(i)==i?"Worn  ":"")+"+"+b.pieces[i]),(i%4)*226-339,2-i/4*66,218);
                    }
                    Button(worn==pick?"Remove":"Equip",-300,-149);
                    Button("Upgrade",0,-149); Button("Return",300,-149);
                    if(note.text=="") note.text=next==0?"Find in treasure or combat":next>b.Limit(pick)?"Max rank":$"Upgrade cost   {20*next} coins   /   {next} ore";
                    break;
                case Page.Skills:
                    title.text=job.Skill+"   /   Skill tree";
                    int branch=b.path[b.hero];
                    details.text=$"{b.Points} points left    /    Level up for points    /    Choose one path    /    Rank 3 recharges faster";
                    for(int i=0;i<2;i++)
                    {
                        int side=i==0?-1:1;
                        Button($"Path {i+1}    {Mathf.Max(0,branch*side)} / 3\n"+b.Branch(side).Replace(" / ","\n"),side*226,-20,440,124);
                    }
                    Button("Free reset",-220,-135); Button("Return",220,-135);
                    break;
                case Page.Craft:
                    title.text=weapon;
                    int id=b.Held;
                    details.text=$"Refine {b.refinements[id]} / {Ledger.RefineCap(id)}     {b.Stats(id).Element}     Rune   "+new[]{"None","Speed","Drain"}[b.runes[id]]+
                        "\n30 coins + 2 ore per change. Replaces the current element or rune.";
                    string[] options={"Refine +3 (need +1)","Ice","Fire","Lightning","Poison","Shadow","Speed rune +15%","Drain 3 on crit","Return"};
                    for(int i=0;i<9;i++) Button(options[i],(i%3-1)*300,2-i/3*70,288);
                    break;
                case Page.Forge:
                    int rank=b.Rank(c.Skill);
                    title.text=c.Skill?skill:weapon;
                    int cap=c.Skill?Ledger.SkillCap:Weapon.Cap;
                    var kit=b.Stats(b.Held>=0?b.Held:job.First);
                    string preview=c.Skill?$"Ability power    {kit.Spell}   >   {kit.Spell+10}":
                        $"Weapon power    {kit.Power}   >   {kit.PowerAt(rank+1,b.Level,b.mastery[b.Held])+3*b.refinements[b.Held]}";
                    if(c.Skill && note.text=="")
                        note.text=b.hero==1?"Two more arrows at ranks 2 and 4":b.hero>=4?"Companion lasts 0.4 s longer per rank":"Area grows 0.2 m per rank";
                    details.text=rank==cap?"Maximum rank reached":preview+$"\nCost    {b.Cost(c.Skill)} coins    /    {b.Materials(c.Skill)} ore";
                    Button("Confirm",-159,-79,300); Button("Cancel",159,-79,300);
                    break;
                case Page.Draft:
                    title.text=run.Route.Here.Name+"   /   Cleared";
                    sub.text=$"RUN POWERS    /    CHOOSE ONE TO OPEN GATE {run.Route.Index+2}    /    HEAL 28";
                    details.text=$"Banked   +{run.Coins} coins   +{run.Ore} ore   +{run.Experience} XP\n{run.Finds}";
                    for(int i=0;i<3;i++)
                    {
                        Gift g=run.Route.Choices[i];
                        Button($"<b>{g}   {run.Route.Gifts.Rank(g)+1} / {(g is Gift.Ice or Gift.Venom?1:2)}</b>\n\n{Blessings.Text[(int)g]}\n<color=#{Gold}>{run.Route.Gifts.Fusions(g)}</color>",(i-1)*303,-73,290,171);
                    }
                    note.text="All powers fade on return to the base";
                    break;
                case Page.End:
                    title.text=run.Route.State==Gate.Won?"Dungeon Cleared":
                        run.Route.Clears==5?"Dungeon Cleared   /   Challenge Failed":"Run Failed";
                    details.text=$"{run.Route.Clears} / 5 cleared      +{run.Coins} coins     +{run.Ore} ore     +{run.Experience} XP\n{run.Finds}";
                    Button("Return to base",0,-70,394);
                    break;
                case Page.Pause:
                    title.text=run==null?"Settings":"Paused";
                    details.text="WASD    Move      J / Click    Strike      Space    Dash      E    Ward\nF    "+job.Skill+"       Q    Auto       Map    Top right       P    Resume";
                    Button(run==null?"Return":"Resume",-335,5,206); Button(run==null?"Main menu":"Retreat",-110,5,206);
                    Button(b.muted?"Unmute":"Mute",110,5,206); Button(b.reduced?"Full FX":"Reduce FX",335,5,206);
                    string powers="";
                    for(int i=0;i<Blessings.Text.Length;i++)
                    {
                        int giftRank=run==null?0:run.Route.Gifts.Rank((Gift)i);
                        if(giftRank>0) powers+=$"    {(Gift)i} +{giftRank}";
                    }
                    if(powers!="" && note.text=="") note.text="Powers"+powers+"   "+run.Route.Gifts.Fusions();
                    string[] names={"Master","Music","Room","FX"};
                    for(int i=0;i<4;i++)
                    {
                        int x=i%2==0?-220:220,y=-77-i/2*68;
                        Button(names[i]+"   "+Mathf.RoundToInt(b.gains[i]*100)+"%    -",x-50,y,261);
                        Button("+",x+144,y,95);
                    }
                    break;
                default:
                    title.text="Leave the vault?";
                    details.text="Cleared rooms stay banked. Current combat and powers are lost.";
                    Button("Retreat",-160,-63); Button("Stay",160,-63);
                    break;
            }
            Paint();
        }
        void Paint()
        {
            for(int i=0;i<Count;i++) cards[i].color=i==cursor?selected:ink;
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
