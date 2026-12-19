using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class RouteTests
    {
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
