using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class BattleTests
    {
        DuelRules rules;
        [SetUp] public void Setup()=>rules=ScriptableObject.CreateInstance<DuelRules>();
        [TearDown] public void Dispose()=>Object.DestroyImmediate(rules);

        [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)][TestCase(4)][TestCase(5)]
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
