using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Necron
{
    public sealed partial class Ledger { public Preferences options=new(); }
    [System.Serializable]
    public sealed class Preferences
    {
        public int shake,fx=2,menu=7,scale,render;
        public bool still,numbers=true;
        public int[] keys=Defaults();
        public static int[] Defaults()=>new[]{(int)Key.J,(int)Key.F,(int)Key.Space,(int)Key.E,(int)Key.W,(int)Key.A,(int)Key.S,(int)Key.D};
        public Key At(int i)=>(Key)keys[i];
        public string Help()=>$"Move   {At(4)}{At(5)}{At(6)}{At(7)}       Attack   {At(0)}       Ability   {At(1)}       Guard   {At(3)}       Dash   {At(2)}       Auto   Q";
        public bool Valid()
        {
            if((uint)shake>2 || (uint)fx>2 || (uint)menu>10 || (uint)scale>2 || (uint)render>2 || keys?.Length!=8) return false;
            for(int i=0;i<8;i++)
            {
                var key=At(i);
                if(key!=Key.Space && (key<Key.A || key>Key.Z || key is Key.M or Key.Q or Key.P)) return false;
                if(System.Array.IndexOf(keys,keys[i])!=i) return false;
            }
            return true;
        }
        public bool Assign(int i,Key key)
        {
            int prev=keys[i]; keys[i]=(int)key;
            if(Valid()) return true;
            keys[i]=prev; return false;
        }
    }
    public sealed partial class Campaign
    {
        int binding=-1;
        public void ApplyOptions()
        {
            var p=Book.options;
            Mix.menuGain=p.menu*.1f;
            var scaler=vault.hud.GetComponentInParent<CanvasScaler>();
            if(scaler!=null) scaler.referenceResolution=new Vector2(1280,720)/(1-p.scale*.075f);
            #if !UNITY_EDITOR
            if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
                urp.renderScale=1-p.render*.15f;
            #endif
        }
        void Access(int n)
        {
            var p=Book.options;
            switch(n)
            {
                case 0: Go(Page.Pause);return;
                case 1: Go(Page.Bind);return;
                case 2: p.menu=(p.menu+1)%11;break;
                case 3: p.shake=(p.shake+1)%3;break;
                case 4: p.still=!p.still;break;
                case 5: p.numbers=!p.numbers;break;
                case 6: p.fx=(p.fx+1)%3;break;
                case 7: p.scale=(p.scale+1)%3;break;
                case 8: p.render=(p.render+1)%3;break;
                case 9: UnityEngine.Screen.fullScreen=!UnityEngine.Screen.fullScreen;break;
            }
            ApplyOptions(); Save(); Go(Page.Access);
        }
        void Bind(Keyboard k)
        {
            Key hit=Key.None;
            for(int i=(int)Key.A;i<=(int)Key.Z;i++) if(k[(Key)i].wasPressedThisFrame) hit=(Key)i;
            if(k.spaceKey.wasPressedThisFrame) hit=Key.Space;
            if(k.escapeKey.wasPressedThisFrame) { binding=-1; Go(Page.Bind); return; }
            if(hit==Key.None) return;
            bool ok=Book.options.Assign(binding,hit);
            binding=-1;
            if(ok) Save();
            Go(Page.Bind,ok?"Binding saved":"Reserved or already in use");
        }
    }
    sealed partial class Folio
    {
        void Options(Campaign c)
        {
            bool bind=c.Screen==Page.Bind;
            Header(c,bind?"Controls":"Accessibility");
            var p=c.Book.options;
            string[] items=bind?new[]{"Attack","Ability","Dash","Guard","Up","Left","Down","Right","Reset bindings"}:
                new[]{"Key bindings","Interface volume   "+p.menu*10+"%","Camera shake   "+p.shake+"/2","Reduced motion   "+(p.still?"On":"Off"),
                    "Damage numbers   "+(p.numbers?"On":"Off"),"Combat effects   "+p.fx+"/2","UI size   "+(100-p.scale*7.5f)+"%",
                    "Render scale   "+(100-p.render*15)+"%","Toggle fullscreen"};
            Say(bind?"Choose an action and press a letter or Space. Q, P and M are reserved.":"Reduced motion overrides shake. Enemy warnings stay visible.",-564,202,1126,19,Dim);
            Action("Return",20,0,-222);
            for(int i=0;i<9;i++)
                Action(items[i]+(bind && i<8?"     "+p.At(i):""),bind?12:11,(i%3-1)*390,105-i/3*107,365,82);
        }
    }
}
