using NUnit.Framework;
using UnityEngine;

namespace Necron.Tests
{
    public class CircuitTests
    {
        [Test] public void MusterAndLimits()
        {
            var rules=ScriptableObject.CreateInstance<DuelRules>();
            try
            {
                int peak=0;
                for(int seed=0;seed<50;seed++)
                {
                    var r=new Route(seed,true,4,4,20,true);
                    foreach(var room in r.All)
                    {
                        var d=new Duel(rules,room,new Ledger().Stats(0),seed,100);
                        Assert.LessOrEqual(d.Mob.Length,8);
                        int count=0;
                        foreach(var h in d.Mob) if(!h.Inactive) count++;
                        peak=Mathf.Max(peak,count);
                        if(room.Shape!=2) continue;
                        Assert.Greater(d.Mob.Length,count);
                        foreach(var h in d.Mob) if(!h.Inactive) h.HP=0;
                        d.Step(.02f,Vector2.up,Vector2.zero,false,false,false);
                        Assert.IsFalse(d.Finished);
                        Assert.IsFalse(d.Mob[d.Target].Inactive);
                    }
                }
                Assert.AreEqual(8,peak);
            }
            finally { Object.DestroyImmediate(rules); }
        }
        [Test] public void StandardAndRecords()
        {
            var b=new Ledger{hero=1,coins=321,version=6,history=null};
            b.xp[1]=20000; b.ranks[3]=8;
            b=Journal.Recover(Journal.Pack(b),"");
            Assert.AreEqual(321,b.coins);
            int day=20261223,seed=Chronicle.Seed(day);
            var a=new Expedition(b,seed,0,true,day,true);
            var fresh=new Expedition(new Ledger{hero=1},seed,0,true,day,true);
            Assert.AreEqual(fresh.Carry,a.Carry);
            CollectionAssert.AreEqual(fresh.Route.Map.Rooms,a.Route.Map.Rooms);
            Assert.Greater(b.Stats(3).Life,a.Carry);
            foreach(int t in new[]{900,740,800}) b.history.Submit(1,0,0,day,true,t,0);
            b.history.Submit(1,2,5,0,false,1000,8);
            var h=Journal.Recover(Journal.Pack(b),"").history;
            Assert.AreEqual(740,h.daily[2]);
            Assert.AreEqual(1000,h.best[47]);
            Assert.AreEqual(8,h.deepest[7]);
            h.Submit(1,0,0,day+1,true,1200,0);
            Assert.AreEqual(1200,h.daily[2]);
        }
        [Test] public void FieldGuide()
        {
            var b=new Ledger();
            var powers=new Blessings();
            powers.Add(Gift.Ice); powers.Add(Gift.Oak);
            b.guide.Learn(powers); b.guide.sightings[3]=1;
            var r=Journal.Recover(Journal.Pack(b),"");
            Assert.AreEqual(4,r.guide.fusions);
            Assert.AreEqual(1,r.guide.sightings[3]);
            var medals=r.guide.Medals(r);
            Assert.AreEqual(40,medals.Count);
            Assert.AreEqual(1,medals.FindAll(m=>m.have==m.goal).Count);
            r.guide.gifts=-1;
            Assert.IsFalse(r.Valid());
        }
        [Test] public void LoadoutRoundTrip()
        {
            var b=new Ledger{coach=true,lesson=7,stars=1};
            b.Wear(0); b.Wear(3);
            Assert.IsTrue(b.StorePack());
            b.Wear(0); b.Equip(-1);
            b=Journal.Recover(Journal.Pack(b),"");
            Assert.IsTrue(b.Starred(0) && b.coach && b.RestorePack());
            Assert.AreEqual(0,b.Worn(0));
            b.packs[1]=8;
            Assert.IsFalse(b.RestorePack());
            Assert.AreEqual(0,b.Worn(0));
        }
        [Test] public void OptionsRoundTrip()
        {
            var b=new Ledger();
            b.options.still=true; b.options.render=2;
            b.options.keys[1]=b.options.keys[0];
            Assert.IsFalse(b.Valid());
            b.options.keys=Preferences.Defaults();
            var r=Journal.Recover(Journal.Pack(b),"");
            Assert.IsTrue(r.options.still);
            Assert.AreEqual(2,r.options.render);
        }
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
