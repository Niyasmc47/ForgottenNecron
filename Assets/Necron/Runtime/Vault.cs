using UnityEngine;
using UnityEngine.InputSystem;

namespace Necron
{
    public sealed class Vault : MonoBehaviour
    {
        public GameObject court,observatory;
        public void Study(bool moon)
        {
            court.SetActive(!moon);
            observatory.SetActive(moon);
            view.backgroundColor=moon ? new Color(.16f,.13f,.31f) : new Color(.12f,.32f,.36f);
            Shader.SetGlobalFloat("_Moon",moon?1:0);
        }
        void OnDisable()
        {
            Shader.SetGlobalFloat("_Moon",0);
            Shader.SetGlobalVector("_Feet",Vector4.one*100);
        }
        public DuelRules rules;
        public Figure keeper,husk;
        public Transform ring,danger,charge,dashTrail,ward,lane,lineFill,impact;
        public Camera view;
        public VaultHud hud;
        public VaultMix mix;
        public Duel Match { get; private set; }
        public bool Paused { get; private set; }
        bool auto;
        float ending,blast,freeze,spark;
        public Transform splinters;
        Vector3 focus,focusSpeed;
        int bus;
        static Vector3 World(Vector2 v) => new Vector3(v.x,0,v.y);
        static bool Has(Cue value,Cue flag) => (value & flag)!=0;
        void Awake() { Match=new Duel(rules); Study(false); }
        void OnApplicationFocus(bool focused)
        {
            if(!focused && Match?.State==Outcome.Fighting) SetPaused(true);
        }

        public void SetPaused(bool value)
        {
            Paused=value;
            hud.Mix(mix,bus,value);
            hud.Draw(Match,rules,auto,value);
        }
        public void Restart()
        {
            Match=new Duel(rules);
            ending=blast=freeze=spark=0;
            focus=focusSpeed=Vector3.zero;
            keeper.ResetPose();
            husk.ResetPose();
            mix.ResetVoices();
            SetPaused(false);
            Present(0,Cue.None,false,false);
        }

        void Update()
        {
            var keys=Keyboard.current;
            var mouse=Mouse.current;
            if(keys==null) return;
            if(keys.vKey.wasPressedThisFrame) Study(!observatory.activeSelf);
            if(keys.rKey.wasPressedThisFrame) { Restart(); mix.Menu(); return; }
            if(keys.escapeKey.wasPressedThisFrame || keys.pKey.wasPressedThisFrame) { SetPaused(!Paused); mix.Menu(); }
            if(keys.mKey.wasPressedThisFrame) { mix.Mute(); hud.Mix(mix,bus,Paused); }
            if(Paused)
            {
                int old=bus;
                if(keys.upArrowKey.wasPressedThisFrame) bus=(bus+3)%4;
                if(keys.downArrowKey.wasPressedThisFrame) bus=(bus+1)%4;
                float volume=(keys.rightArrowKey.wasPressedThisFrame? .1f:0)-(keys.leftArrowKey.wasPressedThisFrame? .1f:0);
                if(volume!=0) { mix.Adjust(bus,volume); mix.Menu(); }
                if(old!=bus || volume!=0) hud.Mix(mix,bus,true);
                return;
            }
            if(keys.qKey.wasPressedThisFrame) auto=!auto;
            Vector2 move=new Vector2(
                (keys.dKey.isPressed || keys.rightArrowKey.isPressed?1:0)-(keys.aKey.isPressed || keys.leftArrowKey.isPressed?1:0),
                (keys.wKey.isPressed || keys.upArrowKey.isPressed?1:0)-(keys.sKey.isPressed || keys.downArrowKey.isPressed?1:0));
            bool click=mouse!=null && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame);
            Vector2 aim=Match.Foe-Match.Player;
            if(click)
            {
                Ray ray=view.ScreenPointToRay(mouse.position.ReadValue());
                if(new Plane(Vector3.up,0).Raycast(ray,out float distance))
                {
                    Vector3 point=ray.GetPoint(distance);
                    aim=new Vector2(point.x,point.z)-Match.Player;
                }
            }
            bool dodge=keys.spaceKey.wasPressedThisFrame || keys.leftShiftKey.wasPressedThisFrame;
            bool guard=keys.eKey.wasPressedThisFrame || mouse!=null && mouse.rightButton.wasPressedThisFrame;
            bool strike=click || keys.jKey.isPressed || keys.jKey.wasPressedThisFrame;
            if(strike && (keys.jKey.wasPressedThisFrame || mouse!=null && mouse.leftButton.wasPressedThisFrame)) Match.Buffer(aim);
            if(move!=Vector2.zero || strike || dodge || guard) mix.Activate();
            Advance(Mathf.Min(Time.deltaTime,.0667f),move,aim,strike,dodge,guard);
        }

        public void Advance(float dt,Vector2 move,Vector2 aim,bool strike,bool dodge,bool guard)
        {
            if(Paused) return;
            if(freeze>0 && !dodge && !guard)
            {
                float held=Mathf.Min(dt,freeze);
                freeze-=held;
                dt-=held;
                if(dt<=0) return;
            }
            freeze=0;
            var player=Match.Player;
            var foe=Match.Foe;
            Cue events=Cue.None;
            int steps=Mathf.Max(1,Mathf.CeilToInt(dt*90));
            for(int n=0;n<steps;n++)
                events|=Match.Step(dt/steps,move,aim,strike,dodge && n==0,auto,guard && n==0);
            if(events!=Cue.None) mix.Feedback(events,Match.Cut);
            if(Has(events,Cue.Hit|Cue.Hurt|Cue.Counter))
            {
                freeze=rules.hitStop*(Has(events,Cue.Counter|Cue.Hurt)||Match.Cut==3?1.82f:Match.Cut==2?1:.73f);
                spark=.19f;
                impact.position=World(Has(events,Cue.Hurt)?Match.Player:Match.Foe)+Vector3.up*.94f;
            }
            if(Match.Finished)
            {
                if(ending==0) mix.Finish(Match.State==Outcome.Cleared);
                ending=Mathf.Min(1,ending+dt*2.25f);
            }
            if(Has(events,Cue.Smash|Cue.Toll)) blast=.126f;
            if(Has(events,Cue.Dash)) dashTrail.position=World(player)+Vector3.up*.1f;
            Present(dt,events,player!=Match.Player,foe!=Match.Foe);
        }

        void Present(float dt,Cue events,bool walking,bool pursuing)
        {
            float dash=Match.Finished?0:Match.Dash/rules.dashDuration;
            dashTrail.gameObject.SetActive(dash>0);
            if(dash>0)
            {
                Vector3 travel=World(Match.Player)+Vector3.up*.1f-dashTrail.position;
                if(travel.sqrMagnitude>.0001f) dashTrail.rotation=Quaternion.LookRotation(travel);
                dashTrail.localScale=new Vector3(.35f*dash,1,travel.magnitude);
            }
            ward.gameObject.SetActive(!Match.Finished && Match.Guard>0 || Has(events,Cue.Counter));
            ward.position=World(Match.Player)+Vector3.up*.14f;
            ward.localScale=Vector3.one*(1.05f+.18f*Match.Guard/rules.guardTime);
            impact.gameObject.SetActive(spark>0);
            splinters.gameObject.SetActive(spark>0);
            if(spark>0)
            {
                splinters.position=impact.position;
                splinters.localScale=Vector3.one*((1.25f-spark*5)*(Match.Cut==3?1.37f:.97f));
                splinters.rotation=Quaternion.Euler(-42,0,Match.Cut*53);
            }
            impact.localScale=Vector3.one*(1.21f-5*spark);
            spark=Mathf.Max(0,spark-dt);
            keeper.Animate(World(Match.Player),World(Match.Facing),dt,walking,
                Has(events,Cue.Swing),Has(events,Cue.Hurt),0,Match.Health==0?ending:0,
                Match.Finished?0:Match.Guard,Match.Finished?0:dash,rules.Lead(Match.Cut),Match.Cut,Match.CutAge+ending*.6f,0,World(Match.Velocity));

            float progress=Match.Windup>0 ? 1-Match.Windup/Match.WarningDuration:0;
            husk.Animate(World(Match.Foe),World(Match.Windup>0 ? Match.Line:Match.Player-Match.Foe),
                dt,pursuing,Has(events,Cue.Smash|Cue.Toll),Has(events,Cue.Hit|Cue.Counter),progress,
                Match.FoeHealth==0?ending:0,lead:0,stagger:Match.Stagger);
            bool warning=Match.Windup>0 || blast>0;
            bool circle=Match.Pattern==Pattern.Smash;
            ring.gameObject.SetActive(warning && circle);
            danger.gameObject.SetActive(warning && circle);
            charge.gameObject.SetActive(warning && circle);
            lane.gameObject.SetActive(warning && !circle);
            lineFill.gameObject.SetActive(warning && !circle);
            if(warning)
            {
                Vector3 origin=World(Match.Threat)+Vector3.up*.09f;
                float fill=blast>0 ? 1:progress;
                if(circle)
                {
                    ring.position=origin;
                    danger.position=origin-Vector3.up*.016f;
                    charge.position=origin+Vector3.up*.008f;
                    ring.localScale=danger.localScale=Vector3.one*rules.enemyReach;
                    charge.localScale=ring.localScale*fill;
                }
                else
                {
                    lane.position=origin;
                    lineFill.position=origin+Vector3.up*.012f;
                    lane.rotation=lineFill.rotation=Quaternion.LookRotation(World(Match.Line));
                    lane.localScale=new Vector3(rules.tollWidth,1,rules.tollLength);
                    lineFill.localScale=new Vector3(rules.tollWidth,1,rules.tollLength*fill);
                }
            }
            blast=Mathf.Max(0,blast-dt);
            hud.Draw(Match,rules,auto,false);
            Shader.SetGlobalVector("_Feet",new Vector4(Match.Player.x,Match.Player.y,Match.Foe.x,Match.Foe.y));
            Vector3 target=World(Match.Player*.30f+Match.Foe*.14f)+Vector3.up*.54f;
            if(dt>0) focus=Vector3.SmoothDamp(focus,target,ref focusSpeed,.16f,24,dt);
            else focus=target;
            view.transform.position=focus-view.transform.forward*24;
            view.orthographicSize=Mathf.Max(6.83f,9.5f/view.aspect);
        }
    }
}
