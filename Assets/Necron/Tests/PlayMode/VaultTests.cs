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
            for(int i=0;i<160;i++)
                match.Step(.01f,Vector2.zero,match.Foe-match.Player,true,false,false);
            yield return null;
            yield return null;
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
