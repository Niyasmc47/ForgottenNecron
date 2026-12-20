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
            for(int i=0;i<100;i++) m.Walk(Vector2.up*Mathf.Sign(m.Wings[0].center.y)*.23f,r);
            Assert.AreEqual("Treasure Room",m.Label(m.Position,r));
            for(int i=0;i<100;i++) m.Walk(Vector2.down*Mathf.Sign(m.Wings[0].center.y)*.23f,r);
            for(int i=0;i<100;i++) m.Walk(Vector2.right*.23f,r);
            Assert.AreEqual(1,r.Index);
            r.Resolve(Outcome.Cleared);
            r.Choose(0);
            for(int i=0;i<110;i++) m.Walk(Vector2.left*.23f,r);
            Assert.Less(m.Position.magnitude,8);
            Assert.AreEqual(2,r.Clears);
            Assert.AreEqual("Knight",Role.Vanguard.Name());
        }

        [Test] public void GeneratedDoorsAndPhysicalReachability()
        {
            var plans=new System.Collections.Generic.HashSet<string>();
            for(int seed=0;seed<250;seed++)
            {
                var route=new Route(seed,false,seed%5);
                var m=route.Map;
                plans.Add(string.Join(";",m.Rooms)+string.Join(";",m.Wings));
                for(int i=0;i<5;i++)
                {
                    var path=m.Paths[i];
                    Assert.AreEqual(m.Rooms[i].xMax,path.xMin);
                    if(i<4) Assert.AreEqual(m.Rooms[i+1].xMin,path.xMax);
                    Assert.GreaterOrEqual(path.width,5);
                    if(i>=3) continue;
                    var wing=m.Wings[i]; var spur=m.Spurs[i];
                    Assert.AreEqual(wing.center.x,spur.center.x);
                    Assert.IsTrue(spur.yMax==wing.yMin || spur.yMin==wing.yMax);
                    foreach(var hall in m.Rooms) Assert.IsFalse(wing.Overlaps(hall));
                }
                // Flood fill walkable tile centres, including actual posts and cut corners.
                var reached=new System.Collections.Generic.HashSet<Vector2Int>();
                var q=new System.Collections.Generic.Queue<Vector2Int>();
                var offsets=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
                q.Enqueue(new Vector2Int(-8,0));
                while(q.Count>0)
                {
                    var p=q.Dequeue();
                    foreach(var step in offsets)
                    {
                        var at=p+step;
                        if(reached.Contains(at)) continue;
                        var v=(Vector2)at+Vector2.one*.5f;
                        if(!m.Floor(v)) continue;
                        bool blocked=false;
                        foreach(var room in route.All)
                            foreach(var post in room.Pillars)
                                if((post-v).sqrMagnitude<1.44f) blocked=true;
                        if(!blocked) { reached.Add(at); q.Enqueue(at); }
                    }
                }
                foreach(var wing in m.Wings) Assert.IsTrue(reached.Contains(Vector2Int.FloorToInt(wing.center)));
                Assert.IsTrue(reached.Contains(Vector2Int.FloorToInt(m.Paths[4].center)));
            }
            Assert.Greater(plans.Count,240);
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
