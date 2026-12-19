using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;
using System.Collections.Generic;

namespace Necron.Editor
{
    public sealed class VaultBuilder
    {
        const string Root = "Assets/Necron/";
        const string ScenePath = Root+"Scenes/BellVault.unity";
        [Serializable] class Part { public string name; public int[] data; }
        [Serializable] class FileData { public Part[] parts; }
        readonly Dictionary<string, Mesh> meshes = new();
        Material stone;
        static Color Hex(string hex)
        {
            if(!ColorUtility.TryParseHtmlString("#"+hex,out var color)) throw new FormatException(hex);
            return color;
        }

        void Import(Part part)
        {
            string path=Root+"Art/"+part.name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool create=mesh==null;
            if (create) mesh=new Mesh { name=part.name };
            else mesh.Clear();
            int count=part.data.Length/10*3;
            var positions=new Vector3[count];
            var colors=new Color32[count];
            var indices=new int[count];
            int index=0;
            for(int i=0;i<part.data.Length;i+=10)
            {
                int rgb=part.data[i];
                Color c=Hex(rgb.ToString("X6")).linear;
                c.a=part.name is "Embers" or "Stars" ? .5f :
                    rgb is 0x38fbe4 or 0xff4735 or 0x57efff or 0xfff29a ? 1 :
                    part.name.StartsWith("Keeper") || part.name.StartsWith("Husk") || part.name=="Ward" ? .25f : 0;
                for(int j=i+1;j<i+10;j+=3)
                {
                    positions[index]=new Vector3(part.data[j],part.data[j+1],part.data[j+2])*.0001f;
                    indices[index]=index;
                    colors[index++]=c;
                }
            }
            mesh.vertices=positions;
            mesh.colors32=colors;
            mesh.triangles=indices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if(create) AssetDatabase.CreateAsset(mesh,path);
            else EditorUtility.SetDirty(mesh);
            meshes[part.name]=mesh;
        }

        static Material Paint(string name,string tint,string shader="Signal")
        {
            string path=Root+"Art/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m)
            {
                m=new Material(Shader.Find("Necron/"+shader));
                AssetDatabase.CreateAsset(m,path);
            }
            m.SetColor("_Tint",Hex(tint));
            EditorUtility.SetDirty(m);
            return m;
        }

        Transform PartObject(string name,Transform parent=null,Material material=null)
        {
            var go=new GameObject(name);
            go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh=meshes[name];
            go.AddComponent<MeshRenderer>().sharedMaterial=material?material:stone;
            return go.transform;
        }

        static Transform Bone(Transform parent,string name,Vector3 at)
        {
            var bone=new GameObject(name).transform;
            bone.SetParent(parent,false);
            bone.localPosition=at;
            return bone;
        }

        // Upper edge follows the shoulders. Lower vertices bend toward a second, delayed bone.
        void Mantle(Figure f,string name)
        {
            var anchor=Bone(f.body,"Mantle pins",Vector3.zero);
            f.cloth=Bone(anchor,"Hem",new Vector3(0,1.25f,-.3f));
            var skin=anchor.gameObject.AddComponent<SkinnedMeshRenderer>();
            var mesh=meshes[name+"Mantle"];
            var vertices=mesh.vertices;
            var weights=new BoneWeight[vertices.Length];
            for(int i=0;i<weights.Length;i++)
            {
                float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.28f,.33f,vertices[i].y));
                weights[i]=new BoneWeight { boneIndex0=0,boneIndex1=1,weight0=1-blend,weight1=blend };
            }
            mesh.bindposes=new[]{Matrix4x4.identity,Matrix4x4.Translate(-f.cloth.localPosition)};
            mesh.boneWeights=weights;
            EditorUtility.SetDirty(mesh);
            skin.bones=new[]{anchor,f.cloth};
            skin.rootBone=anchor;
            skin.sharedMesh=mesh;
            skin.sharedMaterial=stone;
            skin.localBounds=new Bounds(Vector3.up*.76f,Vector3.one*3.6f);
        }

        Figure Actor(string name,Vector3 spawn,Material shadow)
        {
            var f=new GameObject(name).AddComponent<Figure>();
            f.transform.position=spawn;
            f.transform.rotation=Quaternion.LookRotation(-spawn);
            f.body=PartObject(name,f.transform);
            f.armor=f.body.GetComponent<MeshRenderer>();
            f.left=PartObject(name+"Boot",f.transform);
            f.right=PartObject(name+"Boot",f.transform);
            f.helm=PartObject(name+"Helm",f.body);
            f.helm.localPosition=Vector3.up*1.44f;
            f.swordArm=PartObject(name+"Arm",f.body);
            f.swordArm.localPosition=new Vector3(.47f,1.31f,.03f);
            f.offArm=PartObject(name+"Arm",f.body);
            f.offArm.localPosition=new Vector3(-.47f,1.31f,.03f);
            f.blade=PartObject(name+"Blade",f.swordArm);
            f.blade.localPosition=new Vector3(0,-.49f,.12f);
            if(name=="Keeper")
            {
                var shield=PartObject("Ward",f.offArm);
                shield.localPosition=new Vector3(0,-.43f,.16f);
                shield.localRotation=Quaternion.Euler(36,0,0);
            }
            Mantle(f,name);
            f.body.localScale=Vector3.one*(name=="Keeper"?1.04f:1.1f);
            var shade=PartObject("Disk",f.transform,shadow);
            shade.localPosition=Vector3.up*.068f;
            shade.localScale=new Vector3(.53f,1,.36f);
            f.Animate(spawn,-spawn,0,false,false,false,0,0);
            return f;
        }

        static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
            rect.sizeDelta=new Vector2(w,h);
            rect.anchoredPosition=new Vector2(x,y);
            return rect;
        }

        static Image Panel(Transform parent,string color,float x,float y,float w,float h)
        {
            var image=Rect(parent,"Panel",x,y,w,h).gameObject.AddComponent<Image>();
            image.color=Hex(color);
            return image;
        }

        static Image Bar(Transform parent,string color,float x,float y,float w,float h,bool reverse=false)
        {
            var bg=Panel(parent,"384152",x,y,w,h);
            var image=Panel(bg.transform,color,0,0,w,h);
            var rect=image.rectTransform;
            rect.pivot=new Vector2(reverse ? 1:0,.5f);
            rect.anchoredPosition=new Vector2((reverse ? 1:-1)*w*.5f,0);
            return image;
        }

        static Text Label(Transform parent,string content,string color,float x,float y,int size,float width=330)
        {
            var text=Rect(parent,content,x,y,width,38).gameObject.AddComponent<Text>();
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize=size;
            text.fontStyle=FontStyle.Bold;
            text.alignment=TextAnchor.MiddleCenter;
            text.color=Hex(color);
            text.text=content;
            return text;
        }

        static VaultHud Interface()
        {
            var canvas=new GameObject("Interface",typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var hud=canvas.gameObject.AddComponent<VaultHud>();
            var top=Rect(canvas.transform,"Encounter",0,-48,1280,90);
            top.anchorMin=top.anchorMax=new Vector2(.5f,1);
            foreach(int sign in new[]{-1,1})
            {
                Panel(top,"0B1020F2",sign*427,0,318,60);
                Panel(top,"A98451",sign*427,30,318,2);
            }
            hud.health=Label(top,"Vanguard","EAF8FF",-427,9,17);
            hud.enemy=Label(top,"Husk","FFE5CD",427,9,17);
            hud.life=Bar(top,"44E6D8",-427,-9,284,7);
            hud.foeLife=Bar(top,"FF604B",427,-9,284,7,true);
            hud.dash=Bar(top,"EAD19B",-427,-19,137,3);
            hud.dash.transform.parent.GetComponent<RectTransform>().anchoredPosition=new Vector2(-500,-19);
            hud.guard=Bar(top,"9DCAFF",-354,-19,137,3);
            hud.hint=Label(top,"","FFE4AC",0,-5,19,400);
            hud.hint.gameObject.AddComponent<Shadow>();
            hud.audioSettings=Label(top,"","FFE4AC",0,-51,19,760);
            hud.audioSettings.gameObject.SetActive(false);
            var bottom=Rect(canvas.transform,"Commands",0,35,1280,48);
            bottom.anchorMin=bottom.anchorMax=new Vector2(.5f,0);
            hud.controls=Rect(bottom,"Help",0,0,1040,44).gameObject;
            Panel(hud.controls.transform,"0B1020EC",0,0,980,40);
            Label(hud.controls.transform,"WASD   Move      J / Click   Cut      Space   Dash      E   Guard      Q   Auto      P   Pause      V   Study","F6E6C5",0,0,16,964);
            hud.mode=Label(bottom,"Mode","AAFFF2",0,0,16,340);
            hud.prompt=Label(bottom,"Move","FFE3A5",0,52,21,680);
            hud.prompt.gameObject.AddComponent<Shadow>().effectDistance=new Vector2(1,-2);
            return hud;
        }

        public static void Attach()
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(Application.isPlaying || scene.isDirty || scene.path!=ScenePath) throw new InvalidOperationException("Open clean BellVault first");
            var vault=UnityEngine.Object.FindAnyObjectByType<Vault>();
            new VaultBuilder().Relics(vault);
            EditorUtility.SetDirty(vault);
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
        }
        void Relics(Vault vault)
        {
            var data=JsonUtility.FromJson<FileData>(File.ReadAllText("Builds/Foundry/relics.json"));
            foreach(var part in data.parts) Import(part);
            vault.relics=Array.ConvertAll(new[]{"Maul","Knives","Bow","Bolt","Staff","Corona","Cowl","Veil","Beacon"},key=>meshes[key]);
            vault.huskWeapon=vault.husk.blade.GetComponent<MeshFilter>().sharedMesh;
            vault.tones=Array.ConvertAll(new[]{"Willow","Latch","Cinder","Bastion","Volley","Frost","Regent","Passage","Mint"},
                key=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/"+key+".wav")??throw new FileNotFoundException(key));
        }

        [MenuItem("Necron/Rebuild Bell Vault")]
        public static void Build() => new VaultBuilder().Assemble();

        void Assemble()
        {
            if(Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Save the active scene and stop play before rebuilding.");
            var data=JsonUtility.FromJson<FileData>(File.ReadAllText("Builds/Foundry/vault.json"));
            foreach(var part in data.parts) Import(part);
            stone=Paint("Enamel","FFFFFF","Vault");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var vault=new GameObject("Bell Vault").AddComponent<Vault>();
            vault.rules=AssetDatabase.LoadAssetAtPath<DuelRules>(Root+"Duel.asset");
            if(!vault.rules)
            {
                vault.rules=ScriptableObject.CreateInstance<DuelRules>();
                AssetDatabase.CreateAsset(vault.rules,Root+"Duel.asset");
            }
            vault.court=new GameObject("Gilded Weir");
            vault.observatory=new GameObject("Starfall Choir");
            foreach(string part in new[]{"Dial","Ribs","Orchard","Canopy","Embers"})
                PartObject(part,vault.court.transform);
            foreach(string part in new[]{"MoonDial","Arcade","Glass","Geode","Stars"})
                PartObject(part,vault.observatory.transform);
            vault.observatory.SetActive(false);
            Material shadow=Paint("Shadow","050818AA");
            vault.keeper=Actor("Keeper",new Vector3(-2.14f,0,-1.47f),shadow);
            vault.husk=Actor("Husk",new Vector3(2.14f,0,1.47f),shadow);
            vault.keeper.sweep=PartObject("Sweep",vault.keeper.transform,Paint("Cut","8CFFF5E8"));
            vault.keeper.sweep.localScale=Vector3.one*vault.rules.reach;
            vault.keeper.trails=new[]{vault.keeper.sweep,
                PartObject("Sweep",vault.keeper.transform,Paint("Return","B1D9FFD8")),
                PartObject("Sweep",vault.keeper.transform,Paint("Break","FFCA59EF"))};
            foreach(var t in vault.keeper.trails)
            {
                t.localPosition=Vector3.up*1.08f;
                t.gameObject.SetActive(false);
            }
            vault.splinters=PartObject("Splinters",null,Paint("Chips","FFF0A1"));
            vault.splinters.gameObject.SetActive(false);
            vault.dashTrail=PartObject("Lane",null,Paint("Wake","34FFED85"));
            vault.ward=PartObject("Mark",null,Paint("Guard","6FEFFF"));
            vault.lane=PartObject("Lane",null,Paint("Toll","F75B76AA"));
            vault.lineFill=PartObject("Lane",null,Paint("Surge","FFE4A99F"));
            vault.impact=PartObject("Mark",null,Paint("Impact","FFF8BD"));
            vault.impact.rotation=Quaternion.Euler(-44,0,0);
            vault.ring=PartObject("Mark",null,Paint("Ember","FF492E"));
            vault.danger=PartObject("Disk",null,Paint("Threat","FF332437"));
            vault.charge=PartObject("Mark",null,Paint("Spark","FFD086"));
            foreach(var t in new[]{vault.ring,vault.charge,vault.danger,vault.dashTrail,vault.ward,vault.lane,vault.lineFill,vault.impact,vault.keeper.sweep})
                t.gameObject.SetActive(false);
            vault.view=new GameObject("Main Camera").AddComponent<Camera>();
            vault.view.tag="MainCamera";
            vault.view.orthographic=true;
            vault.view.orthographicSize=6.83f;
            vault.view.clearFlags=CameraClearFlags.SolidColor;
            vault.view.backgroundColor=Hex("24555D");
            vault.view.transform.rotation=Quaternion.Euler(41,0,0);
            vault.view.transform.position=-vault.view.transform.forward*24;
            vault.view.gameObject.AddComponent<AudioListener>();
            AudioClip Clip(string name)
            {
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Audio/"+name+".wav");
                if(!clip) throw new FileNotFoundException(name);
                return clip;
            }
            AudioSource Source(string name,bool loop)
            {
                var source=Bone(vault.transform,name,Vector3.zero).gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.loop=loop;
                if(loop) source.clip=Clip(name);
                return source;
            }
            vault.mix=vault.gameObject.AddComponent<VaultMix>();
            vault.mix.menu=Clip("Menu");
            vault.mix.groan=Clip("Groan");
            vault.mix.music=Source("Vigil",true);
            vault.mix.ambience=Source("Crypt",true);
            vault.mix.effects=new AudioSource[6];
            for(int i=0;i<6;i++) vault.mix.effects[i]=Source("Voice "+i,false);
            vault.mix.clips=Array.ConvertAll(new[]{"Swing","Hit","Dash","Warn","Smash","Hurt",
                "Guard","Counter","Toll","Chime","Clear","Fall"},Clip);
            vault.mix.swings=Array.ConvertAll(new[]{"Swing","SwingB","SwingC"},Clip);
            vault.mix.impacts=Array.ConvertAll(new[]{"Hit","HitB","HitC"},Clip);
            Relics(vault);
            vault.hud=Interface();
            vault.hud.Draw(new Duel(vault.rules),vault.rules,false,false);
            EditorUtility.SetDirty(vault.rules);
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
        }
    }
}
