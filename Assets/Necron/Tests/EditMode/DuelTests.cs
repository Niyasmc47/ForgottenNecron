using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class DuelTests
    {
        DuelRules rules;
        Duel duel;
        [SetUp] public void Setup()
        {
            rules=ScriptableObject.CreateInstance<DuelRules>();
            duel=new Duel(rules);
        }
        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        Cue Tick(bool attack=false,bool dash=false,Vector2 move=default) =>
            duel.Step(.01f,move,duel.Foe-duel.Player,attack,dash,false);

        [Test] public void WaitsUntilFirstAction()
        {
            for(int i=0;i<500;i++) Tick();
            Assert.AreEqual(Outcome.Waiting,duel.State);
            Assert.AreEqual(rules.health,duel.Health);
        }
        [Test] public void DashHasFixedDistanceAndCooldown()
        {
            var start=duel.Player;
            Tick(false,true,Vector2.right);
            for(int i=0;i<19;i++) Tick();
            Assert.AreEqual(rules.dashDistance,(duel.Player-start).magnitude,.001);
            Assert.AreEqual(Cue.None,Tick(false,true));
            for(int i=0;i<150;i++) Tick(false,false,Vector2.right);
            Assert.LessOrEqual(duel.Player.magnitude,rules.radius+.001);
        }
        [Test] public void CommitmentRequiresDefense()
        {
            for(int i=0;i<600;i++) Tick(true);
            Assert.AreEqual(Outcome.Fallen,duel.State);
            Assert.AreEqual(0,duel.Health);
            Assert.AreEqual(Cue.None,Tick(true,true));
        }
        [Test] public void WrongDirectionMissesAndConsumesCooldown()
        {
            for(int i=0;i<40;i++) Tick(false,false,duel.Foe-duel.Player);
            var cue=duel.Step(.01f,Vector2.zero,duel.Player-duel.Foe,true,false,false);
            Assert.AreEqual(Cue.Swing,cue & (Cue.Swing|Cue.Hit));
            Assert.AreEqual(rules.foeHealth,duel.FoeHealth);
            Assert.AreEqual(Cue.None,Tick(true)&Cue.Swing);
        }
        [Test] public void TimedDashAvoidsImpactInsideRing()
        {
            rules.dashDistance=.01f;
            Tick(true);
            for(int i=0;i<200 && duel.Windup==0;i++) Tick();
            Assert.Greater(duel.Windup,0);
            for(int i=0;i<100 && duel.Windup>.07f;i++) Tick();
            Tick(false,true);
            for(int i=0;i<10;i++) Tick();
            Assert.Zero(duel.Windup);
            Assert.AreEqual(rules.health,duel.Health);
        }
        [TestCase(30)]
        [TestCase(60)]
        [TestCase(120)]
        public void AutoAndTimedDashesCanClear(int hz)
        {
            for(int i=0;i<hz*14;i++)
                duel.Step(1f/hz,Vector2.zero,duel.Foe-duel.Player,i==0,duel.Windup>0 && duel.Windup<.09f,true);
            Assert.AreEqual(Outcome.Cleared,duel.State);
            Assert.AreEqual(rules.health,duel.Health);
        }

        void WaitForStrike(Pattern pattern)
        {
            for(int i=0;i<500;i++)
            {
                if(duel.Windup>0 && duel.Windup<=.14f && duel.Pattern==pattern) return;
                Tick(i==0 && duel.State==Outcome.Waiting);
            }
            Assert.Fail("Missing warning for "+pattern);
        }

        [Test] public void GuardBlocksOneSlamAndCounters()
        {
            WaitForStrike(Pattern.Smash);
            var events=duel.Step(.01f,Vector2.zero,Vector2.zero,false,false,false,true);
            for(int i=0;i<20;i++) events|=Tick();
            Assert.IsTrue((events & Cue.Counter)!=0);
            Assert.AreEqual(rules.health,duel.Health);
            Assert.AreEqual(rules.foeHealth-rules.riposteDamage,duel.FoeHealth);
            Assert.Zero(duel.Guard);
            Assert.Greater(duel.GuardWait,0);
            Assert.AreEqual(Cue.None,duel.Step(.01f,Vector2.zero,Vector2.zero,false,false,false,true));
        }

        [Test] public void EarlyGuardExpiresAndCannotBeSpammed()
        {
            duel.Step(.01f,Vector2.zero,Vector2.zero,false,false,false,true);
            for(int i=0;i<203;i++) duel.Step(.01f,Vector2.zero,Vector2.zero,false,false,false,true);
            Assert.AreEqual(rules.health-rules.foeDamage,duel.Health);
        }

        [Test] public void TollPiercesGuardAndDoesNotHitBehind()
        {
            WaitForStrike(Pattern.Toll);
            Assert.IsFalse(duel.InDanger(duel.Threat-duel.Line));
            Assert.IsFalse(duel.InDanger(duel.Threat+duel.Line*(rules.tollLength+.01f)));
            Assert.IsTrue(duel.InDanger(duel.Player));
            duel.Step(.01f,Vector2.zero,Vector2.zero,false,false,false,true);
            for(int i=0;i<20;i++) Tick();
            Assert.AreEqual(Outcome.Fallen,duel.State);
        }

        [Test] public void SidestepEscapesLockedLane()
        {
            WaitForStrike(Pattern.Smash);
            for(int i=0;i<150 && duel.Pattern!=Pattern.Toll;i++) Tick();
            Assert.AreEqual(Pattern.Toll,duel.Pattern);
            var axis=duel.Line;
            for(int i=0;i<95;i++) Tick(move:Vector2.Perpendicular(axis));
            Assert.AreEqual(axis,duel.Line);
            Assert.AreEqual(50,duel.Health);
        }

        [Test] public void DiagonalMovementIsNormalizedAndStops()
        {
            for(int i=0;i<40;i++) Tick(move:Vector2.one);
            Vector2 p=duel.Player;
            Tick(move:Vector2.one);
            Assert.AreEqual(rules.speed*.01f,(duel.Player-p).magnitude,.001);
            for(int i=0;i<10;i++) Tick();
            p=duel.Player;
            Tick();
            Assert.AreEqual(p,duel.Player);
        }

        [Test] public void WindupCanBeCancelledByDash()
        {
            for(int i=0;i<40;i++) Tick(move:duel.Foe-duel.Player);
            Tick(true);
            Tick(dash:true);
            for(int i=0;i<20;i++) Tick();
            Assert.AreEqual(rules.foeHealth,duel.FoeHealth);
        }

        [Test] public void ThreeDistinctContactsThenReset()
        {
            rules.foeDamage=1;
            rules.reach=8;
            int strikes=0,contacts=0,elapsed=0;
            for(int i=0;i<200;i++)
            {
                int before=duel.FoeHealth;
                var events=Tick(true);
                if((events&Cue.Swing)!=0)
                {
                    Assert.AreEqual(1+strikes%3,duel.Cut);
                    strikes++;
                    elapsed=0;
                }
                if((events&Cue.Hit)!=0)
                {
                    Assert.That(elapsed*.01f,Is.EqualTo(rules.Lead(duel.Cut)).Within(.011f));
                    Assert.AreEqual(rules.Power(duel.Cut),before-duel.FoeHealth);
                    Assert.AreEqual(strikes,++contacts);
                }
                elapsed++;
            }
            Assert.AreEqual(4,contacts);
        }

        [Test] public void LateTapQueuesOnlyOneReturn()
        {
            Tick(true);
            for(int i=0;i<35;i++) Tick();
            duel.Buffer(Vector2.left);
            for(int i=0;i<10;i++) Tick();
            Assert.AreEqual(2,duel.Cut);
            Assert.AreEqual(Vector2.left,duel.Facing);
            for(int i=0;i<120;i++) Tick();
            Assert.Zero(duel.Attack);
            Tick(true);
            Assert.AreEqual(1,duel.Cut);
        }

        [Test] public void ExpiredTapAndGuardCancel()
        {
            Tick(true);
            duel.Buffer(Vector2.right);
            for(int i=0;i<48;i++) Tick();
            Assert.Zero(duel.Attack);
            Tick(true);
            duel.Buffer(Vector2.left);
            duel.Step(.01f,Vector2.zero,Vector2.up,false,false,false,true);
            Assert.Zero(duel.Cut);
            for(int i=0;i<50;i++) Tick();
            Assert.Zero(duel.Attack);
        }

        [Test] public void FinisherStaggersFreeEnemy()
        {
            rules.reach=8;
            rules.pursuit=.25f;
            for(int i=0;i<125;i++) Tick(true);
            Assert.Greater(duel.Stagger,0);
            var position=duel.Foe;
            for(int i=0;i<5;i++) Tick();
            Assert.AreEqual(position,duel.Foe);
        }
    }
}
