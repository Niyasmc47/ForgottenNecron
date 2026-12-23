namespace Necron
{
    sealed partial class Folio
    {
        void Other(Campaign c)
        {
            var b=c.Book;
            var run=c.Run;
            switch(c.Screen)
            {
                case Page.Title:
                    for(int i=0;i<6;i++) Art(i,-490+i*196,127,184,"FFFFFF",true);
                    Say("<b>F O R G O T T E N   N E C R O N</b>",0,-13,1070,45,Light,80,true);
                    Action("Enter the base",3,0,-116,354,75,"","88512F");
                    Say(c.Notice!=""?c.Notice:$"{b.runs} runs      {b.wins} victories",0,-230,950,19,Dim,44,true);
                    break;
                case Page.Roles:
                    Header(c,"Choose your class");
                    for(int i=0;i<6;i++)
                    {
                        var job=Calling.All[i];
                        int x=(i%3-1)*398,y=123-i/3*252;
                        Button(x,y,379,235);
                        Art(i,x-103,y+37,136,"FFFFFF",true);
                        Say(((Role)i).Name(),x-13,y+74,186,24,Light,44);
                        Say(job.Skill,x-13,y+26,182,19,Mint);
                        Say(job.HP+" HP",x-13,y-9,180,17,Gold);
                        Say(job.Description,x-167,y-71,332,18,Pale,70);
                        tips[i]=(i+1)+"    "+((Role)i).Name()+"    "+job.Description;
                    }
                    break;
                case Page.Relics:
                    Header(c,"Boss relics");
                    Say("Equip one relic across all classes",-580,207,950,19,Dim);
                    for(int i=0;i<5;i++)
                    {
                        int x=(i-2)*235;
                        bool owned=(b.trophies&(1<<i))!=0;
                        Button(x,30,219,250);
                        Art(owned?Regents.Glyphs[i]:19,x,106,50);
                        Say(owned?Regents.Relics[i]:"Unknown",x,43,208,22,Light,36,true);
                        Say(owned?Regents.Effects[i]:Strata.Names[i],x,-2,192,17,Dim,50,true);
                        Say(!owned?"Locked":b.attuned==i+1?"Equipped":"Equip",x,-61,200,17,Mint,32,true);
                        tips[i]=(owned?Regents.Names[i]:Strata.Names[i])+"     "+(owned?"Select again to remove":"Defeat to unlock");
                    }
                    Action("Trade 3 shards for 75 coins and 6 ore",10,-232,-197,569);
                    Action("Return",20,364,-197);
                    break;
                case Page.Dungeons:
                    Header(c,"Dungeon run");
                    Say("Follow gold bridges and the compass prompt",-575,208,755,19,Dim);
                    for(int i=0;i<5;i++)
                    {
                        int x=-472+236*i;
                        bool open=b.CanVisit(i);
                        Button(x,32,220,252);
                        Art(open?3:19,x,102,62,open?Gold:Dim);
                        Say((i+1)+"   "+Strata.Names[i],x,34,210,20,Light,36,true);
                        Say(Strata.Clues[i],x,-6,206,17,Dim,38,true);
                        Say($"Level {1+2*i}    Weapon +{i}",x,-56,211,16,open?Mint:Dim,36,true);
                        tips[i]=open?"Recommended levels are optional. T treasure, ! challenge, B boss.":"Clear the previous floor to unlock.";
                    }
                    Action("Return",20,-455,-190);
                    Action("Mode    "+Threat.Labels[b.mode],16,-102,-190,362,55,"Cycle unlocked difficulties. Floor victories open harder modes.");
                    Action(b.CanVisit(5)?"Endless    Depth "+(b.depth+1):"Endless    Clear Prism Keep",29,351,-190,452,55,"Rotating elite bosses and rising shard rewards.");
                    Action(c.Classic?"Layout   Classic":"Layout   Crossroads",3,404,208,342);
                    Say($"+{7*b.mode} coins and +{6*b.mode} XP per hall",-110,-247,460,17,Mint,32,true);
                    if(b.CanVisit(5)) Say(Threat.Rules[Threat.Cycle(5+b.depth)],351,-247,432,17,Gold,32,true);
                    break;
                case Page.Pause:
                    Header(c,run==null?"Settings":"Paused");
                    Say("WASD   Move        J   Attack        F   "+Calling.All[b.hero].Skill+"        E   Guard        Space   Dash        Q   Auto",0,202,1130,19,Dim,40,true);
                    Action(run==null?"Return":"Resume",20,-423,105,267);
                    Action(run==null?"Main menu":"Retreat",3,-141,105,267);
                    Action(b.muted?"Unmute":"Mute",11,141,105,267);
                    Action(b.reduced?"Full FX":"Reduce FX",2,423,105,267);
                    string[] names={"Master","Music","Room","Effects"};
                    for(int i=0;i<4;i++)
                    {
                        int x=i%2==0?-285:285,y=-9-i/2*115;
                        Action(names[i]+"     "+UnityEngine.Mathf.RoundToInt(b.gains[i]*100)+"%     -",-1,x-60,y,375,68,"Decrease "+names[i]);
                        Action("+",-1,x+201,y,102,68,"Increase "+names[i]);
                    }
                    Action(b.compact?"Map   Compact":"Map   Standard",11,-390,-229,328,55,"Toggle minimap size");
                    if(run!=null) Say(run.Route.Gifts.Fusions(),172,-225,800,17,Mint,56,true);
                    break;
                case Page.Draft:
                    Header(c,"Choose a power");
                    Say(run.Route.Here.Name+" cleared      +"+run.Coins+" coins      +"+run.Ore+" ore      +"+run.Experience+" XP",0,207,1160,21,Light,44,true);
                    for(int i=0;i<3;i++)
                    {
                        var g=run.Route.Choices[i];
                        int x=(i-1)*394;
                        Button(x,0,373,311);
                        Art(2+(int)g,x,98,67);
                        Say(g+"    +"+(run.Route.Gifts.Rank(g)+1),x,28,312,26,Light,44,true);
                        Say(Blessings.Text[(int)g],x,-37,321,18,Pale,74,true);
                        Say(run.Route.Gifts.Fusions(g),x,-107,320,17,Mint,60,true);
                        tips[i]="Pick a temporary power to open the gate. The next hall restores some health.";
                    }
                    Say(run.Finds,0,-218,1100,18,Dim,62,true);
                    break;
                case Page.End:
                    Header(c,run.Route.State==Gate.Won?"Dungeon cleared":run.Route.Clears==5?"Cleared, challenge lost":"Run failed");
                    Art(29,0,124,120);
                    Say($"{run.Route.Clears} of 5 halls      +{run.Coins} coins      +{run.Ore} ore      +{run.Experience} XP",0,0,1100,27,Light,60,true);
                    Say(run.Finds,0,-74,1080,19,Mint,80,true);
                    Say($"{Chronicle.Clock(run.Millis)} active     {run.Dealt} damage dealt     {run.Taken} taken     {run.Blocks} counters",0,-134,1100,19,Gold,36,true);
                    Action("Return to base",20,0,-198,310,65);
                    break;
                default:
                    Header(c,"Leave the dungeon?");
                    Say("Keep settled rewards. Lose the current fight and powers.",0,73,1060,25,Light,60,true);
                    Action("Retreat",3,-164,-60);Action("Stay",20,164,-60);
                    break;
            }
        }
    }
}
