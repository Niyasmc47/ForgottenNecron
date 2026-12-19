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

        public void Draw(Duel duel, DuelRules rules, bool auto, bool paused)
        {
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
