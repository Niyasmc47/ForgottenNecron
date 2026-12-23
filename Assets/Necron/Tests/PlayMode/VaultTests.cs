#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Necron.Tests
{
    public class VaultTests
    {
        [UnityTest]
        public IEnumerator LivePatrol()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Necron/Scenes/BellVault.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var v=Object.FindAnyObjectByType<Vault>();
            var g=v.Game;
            var rows=new System.Text.StringBuilder("role,step,ms,bytes,active,shots,ally,frameMs");
            for(int hero=4;hero<=5;hero++)
            {
                var b=new Ledger{hero=hero,mode=4,cleared=5,depth=8};
                b.xp[hero]=21000; b.skills[hero]=5; b.ranks[b.Held]=8; b.path[hero]=-3;
                g.UseSession(b); g.Pick(0); g.Pick(hero);
                g.Pick(9); g.Pick(2);
                for(int i=1;i<=4;i++) { g.Pick(i); g.Pick(6); }
                g.Pick(0); g.Pick(1); g.Pick(0); g.Pick(0);
                g.Pick(0); g.Pick(7);
                var run=g.Run;
                Assert.AreEqual(5,run.Floor);
                foreach(var power in new[]{Gift.Spark,Gift.Rain,Gift.Echo}) run.Route.Gifts.Add(power);
                var kit=b.Stats(b.Held); run.Route.Gifts.Apply(kit);
                var room=run.Route.All[3];
                var d=new Duel(v.rules,room,kit,73,kit.Life);
                v.StartRoom(d);
                bool ally=false;
                var watch=new System.Diagnostics.Stopwatch();
                for(int tick=0;tick<160 && !d.Finished;tick++)
                {
                    var delta=d.Foe-d.Player;
                    long start=System.GC.GetAllocatedBytesForCurrentThread();
                    watch.Restart();
                    v.Advance(.02f,delta.magnitude>8?delta.normalized:Vector2.zero,delta,true,false,false,tick%15==0);
                    watch.Stop();
                    long bytes=System.GC.GetAllocatedBytesForCurrentThread()-start;
                    int n=0,p=0;
                    foreach(var h in d.Mob) if(!h.Inactive) n++;
                    foreach(var shot in d.Shots) if(shot.Left>0) p++;
                    ally|=d.Summoned;
                    rows.AppendLine();
                    rows.Append($"{hero},{tick},{watch.Elapsed.TotalMilliseconds:F4},{bytes},{n},{p},{d.Summoned},{Time.unscaledDeltaTime*1000:F2}");
                    if(!d.Finished) yield return null;
                }
                Assert.IsTrue(ally);
            }
            System.IO.Directory.CreateDirectory("Builds/Circuit");
            System.IO.File.WriteAllText("Builds/Circuit/live.csv",rows.ToString());
        }
        [UnityTest]
        public IEnumerator SanctuaryThroughVictory()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Necron/Scenes/BellVault.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var v=Object.FindAnyObjectByType<Vault>();
            var game=v.Game;
            for(int role=0;role<6;role++)
            {
                game.UseSession(new Ledger());
                game.Pick(0); game.Pick(role);
                Assert.AreEqual(Page.Lodge,game.Screen);
                game.Pick(9);
                Assert.AreEqual(Page.Records,game.Screen);
                game.Pick(0); game.Pick(1); game.Pick(9); game.Pick(10);
                Assert.IsTrue(game.ClassOnly && game.ByGrade);
                foreach(int weapon in game.Items) Assert.AreEqual(role,(int)Weapon.All[weapon].Owner);
                game.Pick(7);
                game.Pick(8); game.Pick(12);
                Assert.IsTrue(game.Book.compact);
                game.Pick(0);
                game.Pick(5); game.Pick(8); game.Pick(10);
                Assert.AreEqual(0,game.Book.Worn(0));
                game.Pick(1); game.Pick(6);
                Assert.AreEqual(-1,game.Book.Held);
                game.Pick(6); game.Pick(7);
                game.Pick(0); game.Pick(0);
                game.Pause(); game.Pick(0);
                for(int room=0;room<5;room++)
                {
                    Assert.AreEqual(Page.Fight,game.Screen);
                    var d=v.Match;
                    for(int i=0;i<1200 && !game.Exploring && game.Screen==Page.Fight;i++)
                    {
                        var delta=d.Foe-d.Player;
                        bool warn=d.Windup>0 && d.Windup<.155f && d.InDanger(d.Player);
                        v.Advance(.033f,delta.magnitude>d.Loadout.Gear.Reach*.67f?delta.normalized:Vector2.zero,
                            delta,true,warn && d.Pattern!=Pattern.Smash,warn && d.Pattern==Pattern.Smash,i%10==0);
                    }
                    Assert.AreEqual(Outcome.Cleared,d.State,$"{role} room {room}");
                    if(room<4)
                    {
                        Assert.AreEqual(Page.Draft,game.Screen);
                        game.Pick(0);
                    }
                    for(int j=0;j<500 && game.Screen==Page.Fight && game.Exploring;j++)
                    {
                        var p=game.Run.Route.Map.Position;
                        var map=game.Run.Route.Map;
                        Vector2 forward=map.Heading[room];
                        var axis=Vector2.Perpendicular(forward);
                        float offset=Vector2.Dot(p-map.Rooms[room].center,axis);
                        var dir=Mathf.Abs(offset)>.26f?-axis*Mathf.Sign(offset):forward;
                        var eye=v.view.transform.position;
                        v.Advance(.033f,dir,dir,false,false,false);
                        if(!game.Exploring && game.Screen==Page.Fight)
                            Assert.Less(Vector3.Distance(eye,v.view.transform.position),.75f);
                    }
                }
                Assert.AreEqual(Page.End,game.Screen);
                game.Pick(0);
                game.Pick(2); game.Pick(0);
                game.Pick(3); game.Pick(0);
                game.Pick(6); game.Pick(0); game.Pick(0); game.Pick(3);
                Assert.AreEqual(-2,game.Book.path[role]);
                game.Pick(7); game.Pick(0); game.Pick(5); game.Pick(8);
                Assert.AreEqual(1,game.Book.refinements[game.Book.Held]);
                Assert.AreEqual(1,game.Book.Rank(true));
                Assert.AreEqual(1,game.Book.Rank(false));
                game.Pick(0); game.Pick(1);
                Assert.IsTrue(game.Run.Deep);
                Assert.AreEqual(0,game.Run.Route.Index);
                Assert.AreEqual(2,game.Book.runs);
            }
        }

        [UnityTest]
        public IEnumerator VaultLoadsAndResponds()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Necron/Scenes/BellVault.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var vault=Object.FindAnyObjectByType<Vault>();
            Assert.IsNotNull(vault);
            Assert.AreEqual(Outcome.Waiting,vault.Match.State);
            Assert.IsTrue(vault.view.orthographic);
            Assert.AreEqual(12,vault.mix.clips.Length);
            foreach(var clip in vault.mix.clips) Assert.IsNotNull(clip);
            Assert.IsNotNull(vault.mix.menu);
            Assert.IsNotNull(vault.mix.groan);
            vault.Study(true);
            Assert.IsFalse(vault.court.activeSelf);
            Assert.IsTrue(vault.observatory.activeSelf);
            vault.Study(false);
            Assert.IsTrue(vault.court.activeSelf);
            Assert.IsFalse(vault.observatory.activeSelf);
            var match=vault.Match;
            for(int i=0;i<200 && match.Windup<=0;i++)
                vault.Advance(.01f,Vector2.zero,match.Foe-match.Player,true,false,false);
            yield return null;
            yield return null;
            Assert.Greater(match.Windup,0,"Expected the first slam within two seconds including hit-stop");
            Assert.IsTrue(vault.ring.gameObject.activeInHierarchy);
            Assert.Less(vault.hud.foeLife.transform.localScale.x,1);
            Assert.IsTrue(vault.keeper.armor.sharedMaterial.shader.isSupported);
            Assert.AreEqual(2,vault.keeper.GetComponentInChildren<SkinnedMeshRenderer>().bones.Length);
            vault.SetPaused(true);
            float remaining=match.Windup;
            vault.Advance(.05f,Vector2.right,Vector2.up,true,true,false);
            Assert.AreEqual(remaining,match.Windup);
            vault.Restart();
            Assert.IsFalse(vault.Paused);
            Assert.AreEqual(Outcome.Waiting,vault.Match.State);
            Assert.IsFalse(vault.ring.gameObject.activeSelf);
            Assert.AreEqual(vault.rules.health,vault.Match.Health);
            vault.Advance(.016f,Vector2.right,Vector2.right,false,false,true);
            Assert.IsTrue(vault.ward.gameObject.activeSelf);
            vault.mix.Adjust(1,-1);
            Assert.Zero(vault.mix.music.volume);
            Assert.Greater(vault.mix.ambience.volume,0);
            vault.mix.Mute();
            Assert.Zero(vault.mix.ambience.volume);
            vault.mix.Mute();
            Assert.Greater(vault.mix.effects[0].volume,0);
            vault.Restart();
            var seen=new bool[3];
            for(int i=0;i<145;i++)
            {
                var d=vault.Match;
                vault.Advance(.01f,Vector2.zero,d.Foe-d.Player,true,false,false);
                for(int k=0;k<3;k++)
                {
                    if(!vault.keeper.trails[k].gameObject.activeSelf) continue;
                    Assert.AreEqual(k+1,d.Cut);
                    seen[k]=true;
                }
            }
            CollectionAssert.AreEqual(new[]{true,true,true},seen);
        }
    }
}
#endif
