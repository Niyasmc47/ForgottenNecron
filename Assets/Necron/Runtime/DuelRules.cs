using UnityEngine;

namespace Necron
{
    [CreateAssetMenu(menuName = "Necron/Duel rules")]
    public sealed class DuelRules : ScriptableObject
    {
        [Min(1)] public int health = 100, foeHealth = 120, damage = 24, foeDamage = 50;
        [Min(.1f)] public float speed = 5.4f, pursuit = 2.65f, radius = 7.48f;
        [Min(.1f)] public float reach = 2.55f, attackPeriod = .70f, enemyReach = 2.28f;
        [Range(1,180)] public float halfArc = 72;
        [Min(.01f)] public float windup = .69f, recovery = .93f;
        [Min(.01f)] public float dashDuration = .18f, dashCooldown = 1.35f, dashDistance = 3.35f;
        [Min(.01f)] public float anticipation = .102f, hitStop = .048f;
        [Min(.01f)] public float guardTime = .39f, guardCooldown = 2.1f;
        [Min(1)] public int riposteDamage = 18;
        [Min(.1f)] public float tollWindup = .81f, tollLength = 6.4f, tollWidth = .88f;
    }
}
