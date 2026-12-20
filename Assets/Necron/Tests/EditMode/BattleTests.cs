using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class BattleTests
    {
        DuelRules rules;
        [SetUp] public void Setup()=>rules=ScriptableObject.CreateInstance<DuelRules>();
        [TearDown] public void Dispose()=>Object.DestroyImmediate(rules);

        [Test] public void DangerAndModifiersScaleWithBudget()
        {
            float speed=0,harm=0;
            for(int i=0;i<5;i++)
            {
                var route=new Route(27,false,0,i);
                var room=route.All[3];
                var d=new Duel(rules,room,new Kit(0),0,100);
                var h=d.Mob[0];
                Assert.Greater(h.Speed,speed);
                Assert.Greater(h.Harm,harm);
                Assert.AreNotEqual(Trait.None,h.Elite);
                Assert.GreaterOrEqual(d.Duration(h),.54f);
                speed=h.Speed; harm=h.Harm;
            }
            var shield=new Hostile(new Spawn(Kind.Bulwark,0,0),rules,false);
            Assert.IsTrue(shield.Shielded);
            shield.Tell=.1f;
            Assert.IsFalse(shield.Shielded);
        }

        [Test] public void TrapArmsAndSlowsOnce()
        {
            var room=new Chamber("Device",Vector2.zero,false,new Spawn[]{new(Kind.Hound,6,0)});
            var d=new Duel(rules,room,new Kit(8),42,100);
            d.Step(.01f,Vector2.zero,Vector2.right,false,false,false,false,true);
            Assert.Greater(d.TrapTime,0);
            for(int i=0;i<95 && d.TrapTime>0;i++)
                d.Step(.01f,Vector2.zero,Vector2.right,false,false,false);
            Assert.Zero(d.TrapTime);
            Assert.Greater(d.Mob[0].Slow,0);
        }

        [Test] public void EveryFusionIsReachableAndBounded()
        {
            for(int i=0;i<Recipe.All.Length;i++)
            {
                var rule=Recipe.All[i];
                var powers=new Blessings();
                Assert.IsTrue(powers.Add(rule.A) && powers.Add(rule.B));
                var k=new Kit(5);
                powers.Apply(k);
                Assert.IsTrue(k.Has((Fusion)i));
                Assert.IsNotEmpty(powers.Fusions());
                var d=new Duel(rules,new Chamber("Pair",Vector2.zero,false,
                    new Spawn[]{new(Kind.Husk,3,0),new(Kind.Husk,4,1)}),k,1,90);
                d.Step(.01f,Vector2.zero,Vector2.right,false,false,false,false,true);
                Assert.Less(d.Mob[0].HP,d.Mob[0].Max);
                if(i==3) Assert.Greater(d.PoolTime,0);
            }
        }
        [TestCase(7)][TestCase(8)]
        public void CompanionAttacksAndExpires(int id)
        {
            var kit=new Kit(id);
            var room=new Chamber("Trial",Vector2.zero,false,new Spawn[]{new(Kind.Regent,4,0)});
            var d=new Duel(rules,room,kit,34,kit.Life);
            d.Step(.01f,Vector2.zero,Vector2.right,false,false,false,false,true);
            Assert.IsTrue(d.Summoned);
            var origin=d.Ally;
            for(int i=0;i<200;i++) d.Step(.01f,Vector2.zero,Vector2.zero,false,false,false);
            Assert.AreEqual(id==8,origin==d.Ally);
            Assert.Less(d.FoeHealth,d.Mob[0].Max);
            for(int i=0;i<340;i++) d.Step(.01f,Vector2.zero,Vector2.zero,false,false,false);
            Assert.IsFalse(d.Summoned);
        }
        [Test] public void PowersStackAndReset()
        {
            var r=new Route(12);
            for(int i=0;i<4;i++)
            {
                r.Resolve(Outcome.Cleared);
                Assert.IsFalse(r.Choose(-1));
                Assert.AreEqual(3,new System.Collections.Generic.HashSet<Gift>(r.Choices).Count);
                var chosen=r.Choices[1];
                int before=r.Gifts.Rank(chosen);
                Assert.IsTrue(r.Choose(1));
                Assert.AreEqual(before+1,r.Gifts.Rank(chosen));
                Assert.LessOrEqual(before+1,2);
                Assert.AreEqual(0,new Route(12).Gifts.Rank(chosen));
                r.Cross();
            }
        }
        [Test] public void RegentEnragesWithForkedToll()
        {
            var room=new Chamber("trial",new(0,-4),true,new Spawn[]{new(Kind.Regent,0,3)});
            var d=new Duel(rules,room,new Kit(3),7,100);
            var h=d.Mob[0];
            Assert.IsFalse(h.Furious);
            d.Step(.01f,Vector2.up,Vector2.up,false,false,false);
            Assert.AreEqual(Pattern.Eclipse,h.Pattern);
            h.HP=h.Max/2;
            Assert.IsTrue(h.Furious);
            for(int i=0;i<260;i++) d.Step(.01f,Vector2.zero,Vector2.up,false,false,false);
            Assert.GreaterOrEqual(h.Beat,2);
            Assert.IsTrue(d.Shots[0].Enemy && d.Shots[1].Enemy);
        }

        [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)][TestCase(4)][TestCase(5)]
        [TestCase(6)][TestCase(7)][TestCase(8)][TestCase(9)][TestCase(10)][TestCase(11)]
        [TestCase(12)][TestCase(13)][TestCase(14)][TestCase(15)][TestCase(16)][TestCase(17)]
        public void ClearMixedWave(int gear)
        {
            var kit=new Kit(gear);
            var room=new Chamber("trial",new(0,-3),true,new Spawn[]{new(Kind.Seer,3,3),new(Kind.Hound,-4,1)});
            var d=new Duel(rules,room,kit,7,kit.Life);
            Cue actions=0;
            for(int i=0;i<1800 && !d.Finished;i++)
            {
                var v=d.Foe-d.Player;
                actions|=d.Step(.01f,v.magnitude>kit.Gear.Reach*.68f?v.normalized:Vector2.zero,v,true,false,false,false,i==70);
            }
            Assert.AreEqual(Outcome.Cleared,d.State);
            Assert.AreNotEqual(Cue.None,actions&Cue.Cast);
            Assert.AreEqual(kit.Ranged,(actions&Cue.Fire)!=0);
            Assert.IsTrue(d.Mob[0].Dead && d.Mob[1].Dead);
        }
    }
}
