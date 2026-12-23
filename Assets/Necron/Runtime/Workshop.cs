using UnityEngine;
namespace Necron
{
    sealed partial class Folio
    {
        static readonly int[] Slots={26,8,27,25};
        void GearPage(Campaign c)
        {
            bool armor=c.Screen==Page.Armor;
            Header(c,armor?"Equipment":"Inventory");
            var b=c.Book;
            int pick=c.Selected,held=armor?b.Worn(pick):b.Held;
            int rank=armor?b.pieces[pick]:b.ranks[pick];
            int columns=armor?4:3;
            int width=armor?168:224;
            for(int i=0;i<columns*2;i++)
            {
                int x=-582+width/2+i%columns*width,y=92-i/columns*167;
                int j=armor?i:c.Shelf+i;
                if(!armor && j>=c.Items.Length)
                {
                    Button(x,y,width-10,150);
                    Say("Empty",x,y,168,16,Dim,38,true);
                    tips[i]="No further weapons for this class";
                    continue;
                }
                int id=armor?j:c.Items[j];
                int level=armor?b.pieces[id]:b.ranks[id];
                bool worn=(armor?b.Worn(id):b.Held)==id;
                string color=Rarity[(int)(armor?Piece.All[id].Grade:Weapon.All[id].Grade)];
                string name=armor?Piece.All[id].Name:Weapon.All[id].Name;
                Plate(x,y,width-9,154,color);
                Button(x,y,width-13,150);
                tips[i]=armor?Piece.All[id].Effect:Weapon.All[id].Trait;
                tints[i]=pick==id?"284150":"152133";
                Art(armor?Slots[id%4]:WeaponIcon(Weapon.All[id].Style),x,y+28,55,level<0?Dim:color);
                Say(name,x,y-17,width-21,19,color,30,true);
                Say(worn?"Equipped   +"+level:level<0?"Locked":"Rank   +"+level,x,y-47,width-21,16,worn?Mint:Dim,28,true);
                if(!armor && b.Starred(id)) Art(2,x-width/2+29,y+50,21);
                if(worn || level<0) Art(worn?21:19,x+width/2-29,y+50,19,worn?Sea:Dim);
                if(pick==id) { cursor=i; Plate(x,y-72,width-14,5,Sea); }
            }
            Plate(365,3,440,450);
            var piece=armor?Piece.All[pick]:null;
            var weapon=armor?null:Weapon.All[pick];
            string rarity=Rarity[(int)(armor?piece.Grade:weapon.Grade)];
            Say(armor?piece.Slot+"    "+piece.Grade:weapon.Owner.Name()+"    "+weapon.Grade,176,191,380,16,rarity);
            Say("<b>"+(armor?piece.Name:weapon.Name)+(rank<0?"":"   +"+rank)+"</b>",176,145,380,29,Light,46);
            Say(armor?piece.Effect:weapon.Trait,176,96,384,18,Pale,58);
            Plate(365,55,378,1,Rule);
            if(armor)
            {
                int next=rank+1;
                Say("WORN    "+(held<0?"Empty":Piece.All[held].Name+"  +"+b.pieces[held]),176,23,385,18,Mint);
                bool eligible=rank>=0 && rank<b.Limit(pick);
                Say(rank<0?"Find this item in the dungeon":!eligible?"Maximum rank":$"Effect ranks    {next}   >   {next+1}\nCost    {next*20} coins     {next} ore",176,-45,380,18,Gold,74);
                Action(held==pick?"Remove":"Equip",8,270,-153,180);
                Action("Upgrade",5,465,-153,182,48,eligible && b.coins>=20*next && b.ore>=next?"Improve this piece permanently":"Check rank, ownership and materials");
                Action("Return",20,-475,-217,203);
                for(int i=0;i<4;i++)
                {
                    int id=b.Worn(i),x=-500+i*168;
                    Art(Slots[i],x-61,209,26,id<0?Dim:Gold);
                    Say(id<0?Piece.All[i].Slot.ToString():Piece.All[id].Name,x-41,209,114,16,id<0?Dim:Mint);
                }
            }
            else
            {
                var k=b.Stats(pick)??new Kit(pick);
                string delta=held<0 || (int)weapon.Owner!=b.hero?"":$"    ({k.Power-b.Stats(held).Power:+#;-#;0})";
                Say($"Power   {k.Power}{delta}        Crit   {k.Crit:P0}\nReach   {weapon.Reach:0.#} m       Hits every {k.Period(1):0.00} s\n{k.Element}       Mastery   {b.mastery[pick]} kills",176,0,380,18,Pale,96);
                Say("Equipped    "+(held<0?"None":Weapon.All[held].Name+"  +"+b.ranks[held]),176,-73,380,18,Mint);
                Action(held==pick?"Unequip":rank<0?"Locked":(int)weapon.Owner!=b.hero?"Other class":"Equip",13,365,-153,373,58,"Power difference compares your equipped weapon");
                Action("Return",20,-477,-217,200);
                Action($"Page {c.Shelf/6+1} of {(c.Items.Length+5)/6}",20,-253,-217,207);
                Action(c.ClassOnly?"Class only":"All weapons",7,-451,211,260,51,"Toggle weapons for this class");
                Action(c.ByGrade?"Rarity first":"Catalog order",11,-112,211,316,51,"Change sort order");
                Action(b.Starred(pick)?"Unstar":"Star",2,-18,-217,210,48,"Favorites appear first");
                Action(c.Searching?c.Query+"|":c.Query==""?"Search":c.Query,-1,366,-230,372,40,"Type letters. Enter applies. Esc clears.");
            }
        }
        void UpgradePage(Campaign c)
        {
            var b=c.Book;
            bool craft=c.Screen==Page.Craft,skill=!craft && c.Skill;
            int id=b.Held<0?Calling.All[b.hero].First:b.Held;
            var k=b.Stats(id);
            int rank=b.Rank(skill);
            Header(c,craft?"Runes & elements":skill?"Ability upgrades":"Weapon forge");
            Plate(-351,0,456,448);
            Art(skill?6:WeaponIcon(k.Gear.Style),-351,107,114);
            Say("<b>"+(skill?k.Job.Skill:k.Gear.Name)+"   +"+rank+"</b>",-351,-1,410,31,Light,55,true);
            Say(skill?k.Job.Description:k.Gear.Trait,-351,-65,386,19,Dim,76,true);
            Say(skill?"Skill power   "+k.Spell:k.Element+"    Power   "+k.Power,-351,-158,400,21,Mint,50,true);
            if(craft)
            {
                Say("30 coins  +  2 ore per change",-68,207,650,23,Gold);
                Say($"Refinement {b.refinements[id]} of {Ledger.RefineCap(id)}     Rune   "+new[]{"None","Speed","Drain"}[b.runes[id]],-68,158,650,18,Dim);
                string[] options={"Refine +3","Ice","Fire","Lightning","Poison","Shadow","Speed rune","Drain rune","Return"};
                string[] help={"Requires weapon rank +1. Adds 3 power.","Replace infusion with slow on hit","Replace infusion with burn damage","Replace infusion with shock damage","Replace infusion with poison over time","Replace infusion with a low-health execute","Replace rune with +15% attack speed","Replace rune with 3 healing on critical hits","Back to base"};
                for(int i=0;i<9;i++) Action(options[i],new[]{5,1,2,18,24,10,28,22,20}[i],29+219*(i%3),73-i/3*107,205,86,help[i]);
                return;
            }
            bool max=rank>=(skill?Ledger.SkillCap:Weapon.Cap);
            int power=skill?k.Spell:k.Power;
            int next=skill?power+10:k.PowerAt(rank+1,b.Level,b.mastery[id])+3*b.refinements[id]+(b.attuned==4?7:0);
            Say("U P G R A D E    P R E V I E W",-62,196,597,17,Gold);
            Say(skill?"Ability power":"Weapon power",-62,139,270,23);
            Say(max?power.ToString():$"{power}    >    <b>{next}</b>",247,139,291,30,Mint,46);
            Plate(254,100,632,1,Rule);
            Say(skill?(b.hero==1?"Two extra arrows at ranks 2 and 4":b.hero>=4?"Companion duration increases 0.4 s per rank":"Skill radius increases 0.2 m per rank"):"Keeps mastery, infusion and rune",-62,63,644,18,Dim);
            if(!max)
            {
                Art(0,-40,-20,40);Say($"{b.Cost(skill)} coins",0,-20,235,21);
                Art(1,245,-20,40,"81C5FF");Say($"{b.Materials(skill)} ore",288,-20,230,21);
            }
            bool ready=!max && b.coins>=b.Cost(skill) && b.ore>=b.Materials(skill);
            Action(max?"Maximum rank":ready?"Confirm upgrade":"Need materials",5,100,-152,326,66,"Spend only the displayed cost",ready?"88512F":Slate);
            Action("Cancel",20,432,-152,263,66);
        }
        void Skills(Campaign c)
        {
            Header(c,"Skill tree");
            var b=c.Book;
            int branch=b.path[b.hero];
            Say(Calling.All[b.hero].Skill+"    Choose one specialization",-570,208,740,23,Light);
            Say("Each node costs 1 point",284,208,310,17,Gold);
            for(int i=0;i<2;i++)
            {
                int side=i*2-1,y=105-i*180;
                string[] desc=b.Branch(side).Split(" / ");
                Plate(129,y,665,3,Rule);
                for(int n=0;n<3;n++)
                {
                    int x=-195+n*307;
                    bool owned=branch*side>n,ready=branch*side==n && b.Points>0;
                    string color=owned?Mint:ready?Gold:Dim;
                    Plate(x,y,263,133,color);Plate(x,y,259,129,Slate);
                    nodes[3*i+n]=boxes[bx-1];
                    Art(owned?21:ready?2:19,x-92,y+32,27,color);
                    Say(owned?(n==2?"MAX":"LEARNED"):ready?"AVAILABLE":n==0?"LOCKED":"NEEDS RANK "+n,x-66,y+32,180,15,color);
                    Say(n<2?desc[n]:"Faster skill recharge",x,y-22,222,19,Pale,62,true);
                }
                Action("Path "+(i+1),9,-461,y,202,63,"Learn the next node in this path. Reset before switching.");
            }
            Action("Free reset",28,-150,-220,262);
            Action("Return",20,161,-220,262);
        }
    }
}
