using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class CircuitTests
    {
        [Test] public void ThousandPlans()
        {
            int safe=0,west=0,north=0;
            for(int seed=0;seed<1000;seed++)
            {
                var route=new Route(seed,true,seed%5,seed/5%5,seed%35,true);
                var m=route.Map;
                if(m.HasSpring) safe++;
                if(m.Heading[2].x<0) west++;
                if(m.North==1) north++;
                var cells=new System.Collections.Generic.List<RectInt>();
                cells.AddRange(m.Rooms);cells.AddRange(m.Wings);cells.AddRange(m.Spurs);
                cells.AddRange(m.Paths);cells.AddRange(m.Extra);
                for(int i=0;i<cells.Count;i++)
                    for(int j=0;j<i;j++) Assert.IsFalse(cells[i].Overlaps(cells[j]),$"{seed}: {i},{j}");
                for(int i=0;i<5;i++)
                {
                    foreach(var h in route.Here.Wave) Assert.IsTrue(route.Here.Contains(h.At));
                    Assert.IsTrue(route.Resolve(Outcome.Cleared));
                    if(i<4) Assert.IsTrue(route.Choose(0));
                    if(i<3)
                    {
                        var target=m.Wings[i].center;
                        var dir=(target-m.Position).normalized;
                        for(int k=0;k<150 && Vector2.Distance(m.Position,target)>.16f;k++) m.Walk(dir*.25f,route);
                        Assert.Less(Vector2.Distance(m.Position,target),.3f);
                        for(int k=0;k<150 && Vector2.Distance(m.Position,m.Rooms[i].center)>.16f;k++) m.Walk(-dir*.25f,route);
                    }
                    for(int k=0;k<160 && i==route.Index && !m.Outside;k++) m.Walk((Vector2)m.Heading[i]*.25f,route);
                    Assert.IsTrue(i==4?m.Outside:route.Index==i+1,$"{seed} hall {i} {m.Position}");
                    if(i<4)
                    {
                        // Rest the test traveller at the new hall centre after simulated combat.
                        var p=m.Rooms[i+1].center;
                        Assert.IsTrue(m.Floor(p));
                        typeof(Depths).GetMethod("Begin",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(m,new object[]{p});
                    }
                }
            }
            Assert.That(west,Is.InRange(300,700));
            Assert.That(north,Is.InRange(300,700));
            Assert.That(safe,Is.InRange(200,450));
        }
    }
}
