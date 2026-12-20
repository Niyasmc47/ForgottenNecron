using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class LedgerTests
    {
        [Test] public void TierUnlocksAndLegacyEquipment()
        {
            var b=new Ledger{version=5,hero=1,wins=1,runs=2,coins=85,ore=5};
            b.xp[1]=300; b.path[1]=-2; b.runes[3]=1; b.pieces[4]=2; b.Wear(4);
            b=Journal.Recover(Journal.Pack(b),"corrupt");
            Assert.AreEqual(4,b.Worn(0));
            Assert.AreEqual(-2,b.path[1]); Assert.AreEqual(1,b.runes[3]);
            for(int i=1;i<5;i++)
            {
                Assert.IsTrue(b.CanVisit(i));
                Assert.IsFalse(b.CanVisit(i+1));
                var run=new Expedition(b,21,i);
                Assert.AreEqual(i,run.Route.Tier);
                b.Victory(i);
                b=Journal.Recover("",Journal.Pack(b));
            }
            Assert.IsTrue(b.CanVisit(5));
        }

        [Test] public void CheckSlotsAndTransactions()
        {
            var b=new Ledger();
            Assert.IsFalse(b.Equip(1) || b.Equip(3) || b.Equip(6));
            Assert.IsTrue(b.Equip(-1));
            Assert.IsFalse(b.Upgrade(false,-1));
            Assert.IsTrue(b.Equip(0));
            b.coins=48;
            Assert.IsFalse(b.Upgrade(true,0));
            Assert.AreEqual(48,b.coins);
            b.ore=2;
            Assert.IsTrue(b.Upgrade(false,0));
            Assert.IsFalse(b.Upgrade(false,0));
            Assert.IsTrue(b.Upgrade(true,0));
            Assert.Zero(b.coins+b.ore);
            b.xp[0]=50;
            Assert.AreEqual(2,b.Level);
            Assert.AreEqual(20,b.Stats(0).Power);
            Assert.AreEqual(47,b.Stats(0).Spell);
            b.hero=1;
            Assert.AreEqual(1,b.Level);
        }
        [Test] public void DefeatCannotPayForAnUnclearedRoom()
        {
            var b=new Ledger();
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var run=new Expedition(b,22);
                var d=run.Enter(rules);
                Assert.IsFalse(run.Settle());
                for(int i=0;i<4000 && !d.Finished;i++)
                    d.Step(.01f,Vector2.zero,Vector2.down,false,false,false,false,i==0);
                Assert.AreEqual(Outcome.Fallen,d.State);
                Assert.IsTrue(run.Settle());
                Assert.IsFalse(run.Settle() || run.Cross(0));
                Assert.AreEqual(0,b.coins+b.ore+b.wins+b.xp[0]);
            }
            finally { Object.DestroyImmediate(rules); }
        }
        [Test] public void EquipmentUsesOneSlotPerType()
        {
            var b=new Ledger{coins=100,ore=4};
            Assert.IsTrue(b.Wear(0));
            Assert.AreEqual(5,b.Stats(0).Armor);
            Assert.IsFalse(b.Wear(4));
            Assert.IsTrue(b.Improve(0,0));
            Assert.IsFalse(b.Improve(0,0));
            b.pieces[4]=0;
            Assert.IsTrue(b.Wear(4));
            Assert.AreEqual(4,b.Stats(0).Armor);
            Assert.AreEqual(4,Journal.Recover("",Journal.Pack(b)).Worn(0));
        }
        [Test] public void TrainingAndInfusionValidateBeforeSpending()
        {
            var b=new Ledger{coins=200,ore=20};
            Assert.IsFalse(b.Train(-1) || b.Craft(0) || b.Craft(8));
            b.xp[0]=150;
            Assert.IsTrue(b.Train(-1));
            Assert.IsFalse(b.Train(1));
            Assert.IsTrue(b.Train(-1));
            Assert.Zero(b.Points);
            Assert.IsTrue(b.Train(0));
            Assert.AreEqual(2,b.Points);
            Assert.IsTrue(b.Upgrade(false,0) && b.Craft(0) && b.Craft(4) && b.Craft(6));
            Assert.IsFalse(b.Craft(4) || b.Craft(6));
            Assert.AreEqual(86,b.coins);
            var saved=Journal.Recover(Journal.Pack(b),"");
            Assert.AreEqual(Element.Poison,saved.Stats(0).Element);
            Assert.Greater(saved.Stats(0).Haste,1.1f);
        }
        [Test] public void LootOddsAndFallback()
        {
            int[] counts=new int[6];
            for(int i=0;i<100;i++) counts[(int)Loot.Roll(i,true)]++;
            CollectionAssert.AreEqual(new[]{0,0,10,45,32,13},counts);
            var b=new Ledger();
            for(int i=0;i<100;i++)
            {
                int before=b.ore;
                string item=Loot.Award(b,i,true);
                Assert.AreEqual(before+(item==""?1:0),b.ore);
                b=Journal.Recover(Journal.Pack(b),null);
                Assert.IsNotNull(b);
            }
        }
        [Test] public void ImportPhaseThreeWithoutLosingItemsOrSettings()
        {
            var old=new Ledger{version=2,xp=new[]{300,414,50},skills=new[]{2,3,1},hero=1,
                equipped=new[]{1,4,5},ranks=new[]{0,2,0,3,5,1},mastery=new[]{0,2,0,10,20,4},
                gains=new[]{.5f,.4f,.3f,.2f},coins=315,ore=51,wins=2,runs=3,reduced=true};
            var b=Journal.Recover(Journal.Pack(old),"invalid");
            Assert.AreEqual(4,b.Held);
            Assert.AreEqual(5,b.ranks[b.Held]);
            Assert.AreEqual(30,b.ClassMastery);
            Assert.AreEqual(414,b.xp[1]);
            Assert.AreEqual(315,b.coins);
            Assert.AreEqual(51,b.ore);
            Assert.AreEqual(2,b.wins);
            Assert.AreEqual(3,b.skills[1]);
            Assert.IsTrue(b.reduced);
            CollectionAssert.AreEqual(old.gains,b.gains);
            Assert.AreEqual(-1,b.Worn(0));
            Assert.IsTrue(b.Valid());
        }
        [Test] public void ChallengeAndSecretStayClearedOnReturn()
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var b=new Ledger{hero=1};
                b.ranks[3]=5;
                var run=new Expedition(b,42);
                var map=run.Route.Map;
                void Walk(float x,float y)
                {
                    var goal=new Vector2(x,y);
                    for(int n=0;n<300;n++)
                    {
                        var delta=goal-map.Position;
                        if(delta.magnitude<.01f || run.Challenge) return;
                        if(run.Travel(Vector2.ClampMagnitude(delta,.2f))) return;
                        run.Visit(rules);
                    }
                    Assert.Fail($"Blocked near {map.Position} on way to {goal}");
                }
                void Clear(bool side=false)
                {
                    var d=side?run.Battle:run.Enter(rules);
                    for(int n=0;n<1500 && !d.Finished;n++)
                        d.Step(.01f,Vector2.zero,d.Foe-d.Player,true,false,false,false,n==0);
                    Assert.AreEqual(Outcome.Cleared,d.State);
                    Assert.IsTrue(run.Settle());
                    Assert.IsFalse(run.Settle());
                    if(!side) Assert.IsTrue(run.Cross(0));
                }
                Clear();
                Walk(30,0);
                Clear();
                Walk(30,0);
                Walk(30,map.Wings[1].center.y);
                Assert.IsTrue(run.Challenge);
                Assert.IsFalse(run.Travel(Vector2.up));
                Clear(true);
                Assert.IsTrue(map.Visited[1]);
                int coins=b.coins;
                Walk(30,0);
                Walk(30,map.Wings[1].center.y);
                Assert.IsFalse(run.Challenge);
                Assert.AreEqual(coins,b.coins);
                Walk(30,0);
                Walk(60,0);
                Clear();
                Walk(62,0);
                float turn=6*Mathf.Sign(map.Wings[2].center.y);
                Walk(62,turn);
                Walk(60,turn);
                Assert.IsFalse(map.Visited[2]);
                Walk(60,map.Wings[2].center.y);
                Assert.IsTrue(map.Visited[2]);
                coins=b.coins;
                Walk(60,turn);
                Walk(60,map.Wings[2].center.y);
                Assert.AreEqual(coins,b.coins);
            }
            finally { Object.DestroyImmediate(rules); }
        }

        [Test] public void ExploreAndCollectOnce()
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var b=new Ledger{hero=1};
                var run=new Expedition(b,85);
                var d=run.Enter(rules);
                for(int i=0;i<1200 && !d.Finished;i++)
                    d.Step(.01f,Vector2.zero,d.Foe-d.Player,true,false,false);
                Assert.IsTrue(run.Settle() && run.Cross(0));
                void Walk(Vector2 direction,int count)
                {
                    for(int i=0;i<count;i++) { run.Travel(direction*.2f); run.Visit(rules); }
                }
                Walk(Vector2.right,40);
                Walk(Vector2.up*Mathf.Sign(run.Route.Map.Wings[0].center.y),Mathf.RoundToInt(Mathf.Abs(run.Route.Map.Wings[0].center.y)*5));
                Assert.IsTrue(run.Route.Map.Visited[0]);
                int balance=b.coins;
                Walk(Vector2.down*Mathf.Sign(run.Route.Map.Wings[0].center.y),Mathf.RoundToInt(Mathf.Abs(run.Route.Map.Wings[0].center.y)*5));
                Walk(Vector2.up*Mathf.Sign(run.Route.Map.Wings[0].center.y),Mathf.RoundToInt(Mathf.Abs(run.Route.Map.Wings[0].center.y)*5));
                Assert.AreEqual(balance,b.coins);
                Assert.AreEqual(balance,Journal.Recover(Journal.Pack(b),null).coins);
            }
            finally { Object.DestroyImmediate(rules); }
        }

        [Test] public void SaveRecovery()
        {
            var b=new Ledger{revision=4,coins=78,version=1,mastery=null,xp=new int[3],skills=new int[3],equipped=new[]{0,3,5},ranks=new[]{0,-1,-1,0,-1,0}};
            var old=Journal.Pack(b);
            Assert.AreEqual(Ledger.Version,Journal.Recover(old,"{").version);
            b.version=2; b.mastery=new int[6]; b.revision++; b.coins=20;
            var current=Journal.Pack(b);
            Assert.AreEqual(20,Journal.Recover(current,old).coins);
            Assert.IsNull(Journal.Recover("bad",null));
            b.equipped[1]=1;
            Assert.AreEqual(78,Journal.Recover(old,Journal.Pack(b)).coins);
            Assert.AreEqual(78,Journal.Recover(current.Replace("coins","coinsX"),old).coins);
        }
        [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)][TestCase(4)][TestCase(5)]
        public void FullRoute(int hero)
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                var b=new Ledger{hero=hero};
                var run=new Expedition(b,87);
                for(int room=0;room<5;room++)
                {
                    var d=run.Enter(rules);
                    for(int i=0;i<4000 && !d.Finished;i++)
                    {
                        var v=d.Foe-d.Player;
                        var move=v.magnitude>d.Loadout.Gear.Reach*.7f?v.normalized:Vector2.zero;
                        bool threat=d.Windup>0 && d.Windup<.14f && d.InDanger(d.Player);
                        d.Step(.01f,move,v,true,threat && d.Pattern!=Pattern.Smash,false,
                            threat && d.Pattern==Pattern.Smash,i%40==0);
                    }
                    Assert.AreEqual(Outcome.Cleared,d.State,"room "+room);
                    Assert.IsTrue(run.Settle());
                    Assert.IsFalse(run.Settle());
                    if(room<4)
                    {
                        Assert.IsTrue(run.Cross(0));
                        Assert.IsNull(run.Enter(rules));
                        for(int j=0;j<350 && run.Battle!=null;j++)
                        {
                            var p=run.Route.Map.Position;
                            run.Travel(Mathf.Abs(p.y)>.12f?Vector2.down*Mathf.Sign(p.y)*.2f:Vector2.right*.2f);
                        }
                        Assert.IsNull(run.Battle,room+" stuck at "+run.Route.Map.Position);
                    }
                }
                Assert.AreEqual(1,b.wins);
                Assert.Greater(b.Level,1);
                Assert.IsTrue(b.Upgrade(false,0));
                Assert.IsTrue(b.Upgrade(true,0));
                for(int id=0;id<9;id++) Assert.GreaterOrEqual(b.ranks[id],0);
                Assert.AreEqual(1,Journal.Recover("",Journal.Pack(b)).wins);
            }
            finally { Object.DestroyImmediate(rules); }
        }
    }
}
