using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class BuildMatrix
    {
        [Test] public void BoundedEndless()
        {
            Assert.AreEqual(34,new Threat(4,4,1000005).Points);
            var b=new Ledger{cleared=5,depth=1000000,mode=4,runs=1};
            b.Victory(5);
            Assert.IsTrue(b.Valid());
            for(int i=0;i<4;i++)
            {
                var t=new Threat(2,3,5+i);
                Assert.AreEqual(i+1,t.Rule);
                Assert.AreNotEqual(Trait.None,t.Elite(4,0,8));
            }
        }
        [Test] public void Arsenal()
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var log=new System.Text.StringBuilder("weapon,stage,clears,seconds,damageTaken,peakLive,shots,allyTicks");
                for(int id=0;id<18;id++)
                for(int stage=0;stage<3;stage++)
                {
                    int hero=(int)Weapon.All[id].Owner;
                    var b=new Ledger{hero=hero};
                    b.ranks[id]=stage*4;
                    b.skills[hero]=stage==0?0:stage==1?2:5;
                    b.xp[hero]=Ledger.Threshold(stage==0?1:stage==1?12:30);
                    b.mastery[id]=stage*25;
                    b.path[hero]=stage==0?0:stage==1?2:-3;
                    b.runes[id]=stage;
                    if(stage>0) { b.pieces[5]=stage; b.Wear(5); b.Wear(3); }
                    Assert.IsTrue(b.Valid());
                    int wins=0,ticks=0,hurt=0,peak=0,shots=0,ally=0;
                    for(int seed=1;seed<=4;seed++)
                    {
                        var kit=b.Stats(id);
                        if(stage>0)
                        {
                            var gifts=new Blessings();
                            gifts.Add(Recipe.All[seed-1].A); gifts.Add(Recipe.All[seed-1].B);
                            gifts.Apply(kit);
                        }
                        var route=new Route(seed,true,stage*2,stage*2,stage==2?5+seed:0,true);
                        var d=new Duel(rules,route.All[3],kit,seed,kit.Life);
                        for(int i=0;i<1500 && !d.Finished;i++)
                        {
                            var delta=d.Foe-d.Player;
                            bool warn=d.Windup>0 && d.Windup<.16f && d.InDanger(d.Player);
                            d.Step(.02f,delta.magnitude>kit.Gear.Reach*.65f?delta.normalized:Vector2.zero,
                                delta,true,warn && d.Pattern!=Pattern.Smash,false,warn && d.Pattern==Pattern.Smash,i%15==0);
                            ticks++;
                            if(d.Summoned) ally++;
                            int n=0,p=0;
                            foreach(var h in d.Mob) if(!h.Inactive) n++;
                            foreach(var s in d.Shots) if(s.Left>0) p++;
                            peak=Mathf.Max(n,peak); shots=Mathf.Max(p,shots);
                        }
                        hurt+=d.Taken;
                        if(d.State==Outcome.Cleared) wins++;
                        Assert.Greater(d.Dealt,0);
                    }
                    log.AppendLine();
                    log.Append($"{id},{stage},{wins},{ticks*.005f:F2},{hurt/4},{peak},{shots},{ally}");
                }
                System.IO.Directory.CreateDirectory("Builds/Circuit");
                System.IO.File.WriteAllText("Builds/Circuit/matrix.csv",log.ToString());
            }
            finally { Object.DestroyImmediate(rules); }
        }
    }
}
