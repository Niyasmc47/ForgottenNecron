using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class DepthTests
    {
        [Test] public void ExclusiveRelicsAndTrade()
        {
            var b=new Ledger{shards=3,trophies=9};
            Assert.IsTrue(b.Attune(3));
            Assert.AreEqual(24,b.Stats(0).Power);
            Assert.IsFalse(b.Attune(1));
            Assert.IsTrue(b.Attune(0));
            Assert.AreEqual(17,b.Stats(0).Power);
            Assert.IsTrue(b.Salvage());
            Assert.IsFalse(b.Salvage());
            Assert.AreEqual(75,b.coins); Assert.AreEqual(6,b.ore);
            Assert.AreEqual(1,Journal.Recover(Journal.Pack(b),"bad").attuned);
        }
        [TestCase(0,0)][TestCase(1,1)][TestCase(2,2)][TestCase(3,3)][TestCase(4,4)][TestCase(5,2)]
        public void WalkTier(int floor,int mode)
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var b=new Ledger{hero=1,runs=5,wins=5,cleared=5,mode=mode};
                b.ranks[3]=8; b.xp[1]=5250; b.skills[1]=5; b.path[1]=-3;
                b.runes[3]=1; b.pieces[5]=3; b.Wear(5); b.Wear(0);
                var run=new Expedition(b,1945+floor,floor);
                var map=run.Route.Map;
                for(int room=0;room<5;room++)
                {
                    var d=run.Enter(rules);
                    if(room==4) Assert.AreEqual(Regents.Order[run.Route.Tier],d.Mob[0].Kind);
                    for(int i=0;i<2400 && !d.Finished;i++)
                    {
                        var delta=d.Foe-d.Player;
                        bool warn=d.Windup>0 && d.Windup<.15f && d.InDanger(d.Player);
                        d.Step(.01f,delta.magnitude>8?delta.normalized:Vector2.zero,delta,true,
                            warn && d.Pattern!=Pattern.Smash,false,warn && d.Pattern==Pattern.Smash,i%20==0);
                    }
                    Assert.AreEqual(Outcome.Cleared,d.State,$"Floor {floor} room {room}");
                    Assert.IsTrue(run.Settle());
                    Assert.IsFalse(run.Settle());
                    if(room<4) Assert.IsTrue(run.Cross(0));
                    var gate=map.Paths[room];
                    for(int step=0;step<500 && !map.Outside && run.Route.Index==room;step++)
                    {
                        var p=map.Position;
                        float y=p.x<gate.xMin-3?0:gate.center.y;
                        run.Travel(Mathf.Abs(p.y-y)>.13f?Vector2.up*Mathf.Sign(y-p.y)*.2f:Vector2.right*.2f);
                    }
                    Assert.IsTrue(room==4?map.Outside:run.Route.Index>room,$"Stuck {map.Position} hall {room}");
                }
                Assert.IsTrue(b.Attune(run.Route.Tier));
                Assert.GreaterOrEqual(b.shards,floor==5?3:1);
                Assert.AreEqual(floor==5?1:0,b.depth);
                Assert.IsTrue(b.Valid());
            }
            finally {Object.DestroyImmediate(rules);}
        }

        [Test] public void BossPatternsSurvivePhaseChange()
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                for(int tier=0;tier<5;tier++)
                {
                    var room=new Route(436,tier>0,tier).All[4];
                    var k=new Kit(0){Life=2000};
                    var d=new Duel(rules,room,k,3,2000);
                    var h=d.Mob[0];
                    bool cloud=false,fan=false;
                    for(int n=0;n<1500;n++)
                    {
                        if(n==300) h.HP=h.Max/3;
                        d.Step(.01f,Vector2.zero,Vector2.right,n==0,false,false);
                        cloud|=d.CloudTime>0;
                        int count=0;
                        foreach(var shot in d.Shots) if(shot.Left>0 && shot.Enemy) count++;
                        fan|=count>=4;
                    }
                    Assert.IsTrue(h.Furious);
                    Assert.Greater(h.Beat,2,Regents.Names[tier]);
                    if(tier==2) Assert.IsTrue(cloud);
                    if(tier==4) Assert.IsTrue(fan);
                }
            }
            finally {Object.DestroyImmediate(rules);}
        }
    }
}
