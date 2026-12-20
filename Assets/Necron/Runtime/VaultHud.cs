using UnityEngine;
using UnityEngine.UI;

namespace Necron
{
    public sealed class VaultHud : MonoBehaviour
    {
        public GameObject controls;
        public Image life, foeLife, dash, guard;
        public Text health, enemy, mode, prompt, hint, audioSettings;
        int hp = -1, foe = -1;
        Outcome? last;
        bool automatic;
        static void Fill(Image image,float fraction)
        {
            image.rectTransform.localScale=new Vector3(Mathf.Clamp01(fraction),1,1);
        }

        public void Mix(VaultMix mix,int bus,bool visible)
        {
            audioSettings.gameObject.SetActive(visible);
            if(!visible) return;
            string[] names={"MASTER","MUSIC","CRYPT","EFFECTS"};
            float[] levels={mix.master,mix.score,mix.room,mix.sfx};
            audioSettings.text=(mix.Muted?"MUTED    ":"")+"UP / DOWN    "+names[bus]+
                $"   {Mathf.RoundToInt(levels[bus]*100)}%    LEFT / RIGHT";
        }

        int prev=-1,prior=-1,clock=-1;
        Duel current;
        public void Draw(Duel duel, DuelRules rules, bool auto, bool paused)
        {
            if(duel.Loadout!=null)
            {
                var k=duel.Loadout;
                var h=duel.Mob[duel.Target];
                if(current!=duel)
                {
                    current=duel; hp=foe=prev=prior=clock=-1;
                    controls.SetActive(false);
                }
                if(hp!=duel.Health)
                {
                    hp=duel.Health;
                    Fill(life,(float)hp/k.Life);
                    health.text=$"{k.Gear.Owner.Name()}     {hp} / {k.Life}";
                }
                if(foe!=h.HP || prev!=duel.Target)
                {
                    foe=h.HP; prev=duel.Target;
                    Fill(foeLife,(float)foe/h.Max);
                    string name=h.Boss?Regents.Names[h.BossId]+(h.Furious?" II":""):h.Kind.ToString();
                    if(h.Elite!=Trait.None) name=h.Elite+" "+name;
                    enemy.text=$"{foe} / {h.Max}     {name}";
                }
                Fill(dash,1-duel.Cooldown/rules.dashCooldown);
                Fill(guard,1-duel.GuardWait/rules.guardCooldown);
                int seconds=Mathf.CeilToInt(duel.Ability);
                if(clock!=seconds || automatic!=auto)
                {
                    clock=seconds; automatic=auto;
                    mode.text=$"Hall {k.RoomNumber} of 5     "+(seconds==0?"READY":seconds+"s")+(auto?"     AUTO":"");
                }
                string warning=duel.ChillTime>0?"SLOWED":h.Shielded?"Shield up   Attack during windup":"";
                foreach(var foeActor in duel.Mob)
                    if(foeActor.Tell>0) warning=foeActor.Pattern==Pattern.Eclipse?"ECLIPSE   /   MOVE":
                        foeActor.Pattern==Pattern.Smash?"SLAM   /   E GUARD":"TOLL   /   SIDESTEP";
                if(hint.text!=warning) hint.text=warning;
                int state=(int)duel.State;
                if(prior!=state)
                {
                    prior=state;
                    prompt.text=state==0 && duel.Mob[0].Boss?Regents.Hints[duel.Mob[0].BossId]:state==0?duel.Room.Name+"     P   Help":"";
                }
                return;
            }
            if (hp != duel.Health)
            {
                hp = duel.Health;
                Fill(life,(float)hp/rules.health);
                health.text = $"VANGUARD     {hp} / {rules.health}";
            }
            if (foe != duel.FoeHealth)
            {
                foe = duel.FoeHealth;
                Fill(foeLife,(float)foe/rules.foeHealth);
                enemy.text = $"{foe} / {rules.foeHealth}     BELL HUSK";
            }
            Fill(dash,1-duel.Cooldown/rules.dashCooldown);
            Fill(guard,1-duel.GuardWait/rules.guardCooldown);
            string tell=paused || duel.Finished ? "" : duel.Windup>0 ?
                duel.Pattern==Pattern.Smash ? "SLAM    /    E  GUARD" : "TOLL    /    SIDESTEP" :
                duel.Guard>0 ? "GUARD" : "";
            if(hint.text!=tell) hint.text=tell;
            if (last == duel.State && automatic == auto && !paused) return;
            last = paused ? null : duel.State;
            automatic = auto;
            controls.SetActive(paused || duel.State!=Outcome.Fighting);
            mode.text = auto && !controls.activeSelf ? "AUTO" : "";
            prompt.text = paused ? "PAUSED     /     ESC TO RESUME" : duel.State switch
            {
                Outcome.Waiting => "MOVE TO BEGIN",
                Outcome.Cleared => "VAULT CLEARED     /     R TO RETRY",
                Outcome.Fallen => "FALLEN     /     R TO RETRY",
                _ => ""
            };
        }
    }
}
