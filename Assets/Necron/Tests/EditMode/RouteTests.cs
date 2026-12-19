using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class RouteTests
    {
        [Test] public void DoorsBranchesAndBacktracking()
        {
            var r=new Route(7);
            var m=r.Map;
            Assert.IsFalse(m.Floor(new Vector2(12,3)));
            Assert.IsTrue(m.Floor(new Vector2(12,0)));
            Assert.IsFalse(m.Visited[2]);
            m.Walk(Vector2.right,r);
            Assert.AreEqual(Vector2.zero,m.Position);
            r.Resolve(Outcome.Cleared);
            r.Choose(0);
            for(int i=0;i<100;i++) m.Walk(Vector2.up*.23f,r);
            Assert.AreEqual("Treasure Room",m.Label(m.Position,r));
            for(int i=0;i<100;i++) m.Walk(Vector2.down*.23f,r);
            for(int i=0;i<100;i++) m.Walk(Vector2.right*.23f,r);
            Assert.AreEqual(1,r.Index);
            r.Resolve(Outcome.Cleared);
            r.Choose(0);
            for(int i=0;i<90;i++) m.Walk(Vector2.left*.23f,r);
            Assert.Less(m.Position.magnitude,.5f);
            Assert.AreEqual(2,r.Clears);
            Assert.AreEqual("Knight",Role.Vanguard.Name());
        }

        [Test] public void DefeatSealsExit()
        {
            var r=new Route(8);
            Assert.IsFalse(r.Cross());
            Assert.IsFalse(r.Resolve(Outcome.Waiting));
            Assert.IsTrue(r.Resolve(Outcome.Fallen));
            Assert.IsFalse(r.Resolve(Outcome.Cleared));
            Assert.Zero(r.Clears);
        }
        [Test] public void ReproducibleSafeRooms()
        {
            for(int seed=0;seed<64;seed++)
            {
                var a=new Route(seed);
                var b=new Route(seed);
                for(int i=0;i<5;i++)
                {
                    Assert.AreEqual(i,a.Index);
                    var room=a.Here;
                    Assert.AreEqual(room.Entry,room.Walk(room.Entry,7));
                    CollectionAssert.AreEqual(room.Wave,b.Here.Wave);
                    foreach(var spawn in room.Wave)
                    {
                        Assert.Greater(Vector2.Distance(room.Entry,spawn.At),4);
                        Assert.AreEqual(spawn.At,room.Walk(spawn.At,7));
                    }
                    Assert.IsTrue(a.Resolve(Outcome.Cleared));
                    Assert.IsFalse(a.Resolve(Outcome.Cleared));
                    Assert.IsFalse(a.Cross());
                    if(i==4) break;
                    b.Resolve(Outcome.Cleared);
                    Assert.IsTrue(a.Choose(0)); b.Choose(0); Assert.IsFalse(a.Choose(1));
                    Assert.IsTrue(a.Cross() && b.Cross());
                }
                Assert.AreEqual(Gate.Won,a.State);
                Assert.AreEqual(5,a.Clears);
            }
        }
    }
}
