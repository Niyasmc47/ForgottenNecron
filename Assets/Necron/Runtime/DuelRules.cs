using UnityEngine;

namespace Necron
{
    [CreateAssetMenu(menuName = "Necron/Duel rules")]
    public sealed class DuelRules : ScriptableObject
    {
        [Min(1)] public int health = 100, foeHealth = 150, damage = 17, foeDamage = 50;
        [Min(.1f)] public float speed = 5.4f, pursuit = 2.65f, radius = 7.48f;
        [Min(.1f)] public float reach = 2.55f, attackPeriod = .425f, enemyReach = 2.28f;
        [Range(1,180)] public float halfArc = 72;
        [Min(.01f)] public float windup = .69f, recovery = .93f;
        [Min(.01f)] public float dashDuration = .18f, dashCooldown = 1.35f, dashDistance = 3.35f;
        [Min(.01f)] public float anticipation = .092f, hitStop = .036f;
        [Min(.01f)] public float returnPeriod=.49f, finisherPeriod=.81f;
        [Min(.01f)] public float returnLead=.123f, finisherLead=.244f;
        [Min(1)] public int returnDamage=21, finisherDamage=34;
        [Min(.01f)] public float inputBuffer=.17f, chainWindow=.42f, stagger=.24f;
        [Min(1)] public float acceleration=85, braking=106, reversing=142;

        public float Period(int cut) => cut==3?finisherPeriod:cut==2?returnPeriod:attackPeriod;
        public float Lead(int cut) => Mathf.Min(Period(cut)*.8f,cut==3?finisherLead:cut==2?returnLead:anticipation);
        public int Power(int cut) => cut==3?finisherDamage:cut==2?returnDamage:damage;
        [Min(.01f)] public float guardTime = .39f, guardCooldown = 2.1f;
        [Min(1)] public int riposteDamage = 18;
        [Min(.1f)] public float tollWindup = .81f, tollLength = 6.4f, tollWidth = .88f;
    }
}
