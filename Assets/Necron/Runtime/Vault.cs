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
        void OnDestroy() { stage?.Dispose(); dungeon?.Dispose(); }
        void OnDisable()
        {
            Shader.SetGlobalFloat("_Moon",0);
            Shader.SetGlobalFloat("_Journey",0);
            Shader.SetGlobalVector("_Feet",Vector4.one*100);
        }
        public Mesh[] relics;
        public Mesh huskWeapon;
        public AudioClip[] tones;
        EncounterView stage;
        Masonry dungeon;
        Cartography chart;
        float found;
        Gate lastGate;
        bool lastChallenge;
        public void Detail(bool full)=>dungeon?.Detail(full);
        void DungeonView()
        {
            if(Game.Run.Route.Index==0 && !Game.Run.Challenge)
            {
                dungeon?.Dispose();
                dungeon=new Masonry(keeper.armor.sharedMaterial,Game.Run.Route);
                Detail(!Game.Book.reduced);
            }
            court.SetActive(false);
            observatory.SetActive(false);
            view.backgroundColor=new Color(.085f,.123f,.21f);
            Shader.SetGlobalFloat("_Journey",1);
            lastGate=Game.Run.Route.State;
            lastChallenge=Game.Run.Challenge;
            dungeon.Show(Game.Run.Route,Game.Run.Challenge);
        }
        public Campaign Game { get; private set; }
        public DuelRules rules;
        public Figure keeper,husk;
        public Transform ring,danger,charge,dashTrail,ward,lane,lineFill,impact;
        public Camera view;
        public VaultHud hud;
        public VaultMix mix;
        public Duel Match { get; private set; }
        public bool Paused { get; private set; }
        bool auto;
        readonly Preferences fallback=new();
        float ending,freeze,spark;
        public Transform splinters;
        Vector3 focus,focusSpeed;

        static Vector3 World(Vector2 v) => new Vector3(v.x,0,v.y);
        static bool Has(Cue value,Cue flag) => (value & flag)!=0;
        void Awake()
        {
            Match=new Duel(rules);
            Study(false);
            if(relics==null || relics.Length!=9) return;
            stage=new EncounterView(this);
            chart=new Cartography(this);
            Game=new Campaign(this);
            auto=Game.Book.auto;
            Game.ApplyOptions();
        }
        void OnApplicationFocus(bool focused)
        {
            if(!focused && Match?.State==Outcome.Fighting && Game?.Screen==Page.Fight) Game.Pause();
        }

        public void SetPaused(bool value)
        {
            Paused=value;

            hud.Draw(Match,rules,auto,value);
        }
        public void Restart()
        {
            StartRoom(new Duel(rules));
        }
        public void StartRoom(Duel duel)
        {
            Match=duel;
            hud.guard.transform.parent.gameObject.SetActive(true);
            hud.dash.transform.parent.gameObject.SetActive(true);
            stage?.Reset(duel);
            if(duel.Room!=null)
            {
                Shader.SetGlobalFloat("_Moon",duel.Room.Night?1:0);
                DungeonView();
            }
            ending=freeze=spark=found=0;
            if(duel.Room==null || Game.Run.Route.Index==0 && !Game.Run.Challenge)
                focus=focusSpeed=Vector3.zero;
            keeper.ResetPose();
            husk.ResetPose();
            mix.ResetVoices();
            SetPaused(false);
            Present(0,Cue.None,false,false);
        }

        void Update()
        {
            #if UNITY_EDITOR
            // A domain reload during Play Mode loses the nonserialized campaign.
            // Do not process the scene with partially restored objects or write a save.
            if(Match==null)
            {
                Debug.LogError("Bell Vault lost its runtime session after a script reload. Exit Play Mode and press Play again to reopen the last saved rewards.",this);
                enabled=false;
                return;
            }
            #endif
            var keys=Keyboard.current;
            var mouse=Mouse.current;
            if(keys==null) return;
            if(Match.Room==null && keys.vKey.wasPressedThisFrame) Study(!observatory.activeSelf);
            if(Game!=null) chart.Draw(Game.Run,Game.Exploring?Game.Run.Route.Map.Position:Match.Player,Game.Screen==Page.Fight,Game.Exploring,Game.Book.compact);
            if(Game!=null && Game.Tick(keys,mouse))
            {
                return;
            }
            if(Paused || Match.Finished && ending>=1 && !Game.Exploring) return;
            if(Game?.Screen==Page.Fight && Game.Run.Route.State!=Gate.Won) Game.Run.TimeElapsed+=Time.unscaledDeltaTime;
            if(keys.tabKey.wasPressedThisFrame && Game!=null) { Game.Book.compact=!Game.Book.compact; Game.Save(); }
            if(keys.mKey.wasPressedThisFrame) { mix.Mute(); Game?.Save(); }
            if(keys.qKey.wasPressedThisFrame)
            {
                auto=!auto;
                if(Game!=null) { Game.Book.auto=auto; Game.Save(); }
            }
            var controls=Game?.Book.options??fallback;
            Vector2 move=new Vector2(
                (keys[controls.At(7)].isPressed || keys.rightArrowKey.isPressed?1:0)-(keys[controls.At(5)].isPressed || keys.leftArrowKey.isPressed?1:0),
                (keys[controls.At(4)].isPressed || keys.upArrowKey.isPressed?1:0)-(keys[controls.At(6)].isPressed || keys.downArrowKey.isPressed?1:0));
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
            bool dodge=keys[controls.At(2)].wasPressedThisFrame || keys.leftShiftKey.wasPressedThisFrame;
            bool guard=keys[controls.At(3)].wasPressedThisFrame || mouse!=null && mouse.rightButton.wasPressedThisFrame;
            bool strike=click || keys[controls.At(0)].isPressed || keys[controls.At(0)].wasPressedThisFrame;
            if(strike && (keys[controls.At(0)].wasPressedThisFrame || mouse!=null && mouse.leftButton.wasPressedThisFrame)) Match.Buffer(aim);
            if(move!=Vector2.zero || strike || dodge || guard) mix.Activate();
            Advance(Mathf.Min(Time.deltaTime,.0667f),move,aim,strike,dodge,guard,keys[controls.At(1)].wasPressedThisFrame);
        }

        public void Advance(float dt,Vector2 move,Vector2 aim,bool strike,bool dodge,bool guard,bool skill=false)
        {
            if(Paused) return;
            if(Game!=null && Game.Exploring)
            {
                var route=Game.Run.Route;
                if(lastGate!=route.State || lastChallenge!=Game.Run.Challenge)
                {
                    dungeon.Show(route);
                    lastGate=route.State;
                    lastChallenge=Game.Run.Challenge;
                }
                var map=route.Map;
                var dir=Vector2.ClampMagnitude(move,1);
                Game.Travel(dir*dt*Match.Loadout.Speed);
                if(!Game.Exploring || Game.Screen!=Page.Fight) return;
                var point=World(map.Position);
                keeper.Animate(point,World(dir),dt,dir!=Vector2.zero,false,false,0,0,velocity:World(dir)*5);
                Shader.SetGlobalVector("_Feet",new Vector4(point.x,point.z,-100,-100));
                if(Game.Run.SidePaid) { found=2; dungeon.Show(route); }
                found-=dt;
                hud.prompt.text=found>0?"Treasure collected":(route.Final?"Exit    ":"Gate open    ")+map.Direction(route.Index);
                hud.hint.text=Game.Book.coach?"Walk through the gate or reach a chest for loot":"";
                hud.enemy.text=route.Final?"Exit":"Explore";
                hud.guard.transform.parent.gameObject.SetActive(false);
                hud.dash.transform.parent.gameObject.SetActive(false);
                hud.mode.text="Tab    Map";
                focus=Vector3.SmoothDamp(focus,point+Vector3.up*.54f,ref focusSpeed,.14f,30,dt);
                view.transform.position=focus-view.transform.forward*24;
                return;
            }
            if(freeze>0 && !dodge && !guard && !skill)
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
                events|=Match.Step(dt/steps,move,aim,strike,dodge && n==0,auto,guard && n==0,skill && n==0);
            if(events!=Cue.None)
            {
                var k=Match.Loadout;
                Cue sound=events;
                if(k!=null)
                {
                    int id=k.Model;
                    if(k.Ranged) sound&=~Cue.Swing;
                    if(Has(events,Cue.Fire)) mix.Play(tones[id-3]);
                    if(Has(events,Cue.Swing) && id is 1 or 2)
                    {
                        sound&=~Cue.Swing;
                        mix.Play(mix.swings[Match.Cut-1],id==1?.72f:1.38f);
                    }
                    if(Has(events,Cue.Cast)) mix.Play(tones[3+(int)k.Gear.Owner%3],(int)k.Gear.Owner>=3?.73f:1);
                    if(Match.Mob[0].Boss && Has(events,Cue.Chime|Cue.Warn)) mix.Play(tones[Regents.Sounds[Match.Mob[0].BossId]],.84f+.07f*Match.Mob[0].BossId);
                }
                mix.Feedback(sound,Match.Cut);
            }
            if(Has(events,Cue.Hit|Cue.Hurt|Cue.Counter))
            {
                freeze=rules.hitStop*(Has(events,Cue.Counter|Cue.Hurt)||Match.Cut==3?1.82f:Match.Cut==2?1:.73f);
                spark=.19f;
                impact.position=World(Has(events,Cue.Hurt)?Match.Player:Match.Contact)+Vector3.up*.94f;
            }
            if(Match.Finished)
            {
                if(ending==0) mix.Finish(Match.State==Outcome.Cleared);
                ending=Mathf.Min(1,ending+dt*2.25f);
            }

            if(Has(events,Cue.Dash)) dashTrail.position=World(player)+Vector3.up*.1f;
            Present(dt,events,player!=Match.Player,foe!=Match.Foe);
            if(Game?.Book.coach==true && Match.Room!=null)
            {
                var b=Game.Book;
                if(move!=Vector2.zero) b.lesson|=1;
                if(Has(events,Cue.Swing|Cue.Fire)) b.lesson|=2;
                if(Has(events,Cue.Dash)) b.lesson|=4;
                if(Has(events,Cue.Guard)) b.lesson|=8;
                if(Has(events,Cue.Cast)) b.lesson|=16;
                hud.prompt.text=b.Tip();
            }
            if(ending>=1 && Match.Room!=null) Game.Results();
        }

        void Present(float dt,Cue events,bool walking,bool pursuing)
        {
            float dash=Match.Finished?0:Match.Dash/rules.dashDuration;
            var pref=Game?.Book.options??fallback;
            dashTrail.gameObject.SetActive(dash>0 && !pref.still && pref.fx>0);
            if(dash>0)
            {
                Vector3 travel=World(Match.Player)+Vector3.up*.1f-dashTrail.position;
                if(travel.sqrMagnitude>.0001f) dashTrail.rotation=Quaternion.LookRotation(travel);
                dashTrail.localScale=new Vector3(.35f*dash,1,travel.magnitude);
            }
            ward.gameObject.SetActive(!Match.Finished && Match.Guard>0 || Has(events,Cue.Counter));
            ward.position=World(Match.Player)+Vector3.up*.14f;
            ward.localScale=Vector3.one*(1.05f+.18f*Match.Guard/rules.guardTime);
            impact.gameObject.SetActive(spark>0 && pref.fx>0);
            splinters.gameObject.SetActive(spark>0 && !pref.still && pref.fx==2 && Game?.Book.reduced!=true);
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
                Match.Finished?0:Match.Guard,Match.Finished?0:dash,Match.Lead(Match.Cut),Match.Cut,Match.CutAge+ending*.6f,0,World(Match.Velocity));

            stage?.Draw(Match,dt,events);
            hud.Draw(Match,rules,auto,false);
            Shader.SetGlobalVector("_Feet",new Vector4(Match.Player.x,Match.Player.y,Match.Foe.x,Match.Foe.y));
            Vector3 target=World(Match.Room==null?Match.Player*.30f+Match.Foe*.14f:Match.Player+(pref.still?Vector2.zero:Vector2.ClampMagnitude((Match.Foe-Match.Player)*.34f,3.5f)))+Vector3.up*.54f;
            if(dt>0) focus=Vector3.SmoothDamp(focus,target,ref focusSpeed,.16f,24,dt);
            else if(Match.Room==null || Game.Run.Route.Index==0 && !Game.Run.Challenge) focus=target;
            view.transform.position=focus-view.transform.forward*24;
            if(!pref.still && pref.shake>0 && spark>0)
                view.transform.position+=Vector3.right*(Mathf.Sin(spark*89)*spark*.36f*pref.shake);
            view.orthographicSize=Mathf.Max(Match.Mob[0].Boss?7.5f:6.83f,9.5f/view.aspect);
        }
    }
}
