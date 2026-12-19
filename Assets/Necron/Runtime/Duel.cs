using UnityEngine;

namespace Necron
{
    public enum Outcome { Waiting, Fighting, Cleared, Fallen }
    public enum Pattern { Smash, Toll }

    [System.Flags]
    public enum Cue
    {
        None=0, Swing=1, Hit=2, Dash=4, Warn=8, Smash=16, Hurt=32,
        Guard=64, Counter=128, Toll=256, Chime=512
    }

    // Timers advance in bounded simulation steps. Damage and presentation share one impact event.
    public sealed class Duel
    {
        readonly DuelRules rules;
        Vector2 dodge, velocity, cutDirection;
        float recovery, contact, buffered, chain;
        Vector2 bufferedAim;
        public int Cut { get; private set; }
        public float Stagger { get; private set; }
        public Vector2 Velocity => velocity;
        public float CutAge => rules.Period(Cut)-Attack;
        public void Buffer(Vector2 aim)
        {
            buffered=rules.inputBuffer;
            bufferedAim=aim;
        }

        void CancelCut()
        {
            buffered=chain=contact=0;
            Cut=0;
            Attack=Mathf.Min(Attack,.17f);
        }
        Pattern next;
        public Vector2 Player { get; private set; }
        public Vector2 Foe { get; private set; }
        public Vector2 Facing { get; private set; }
        public Vector2 Threat { get; private set; }
        public Vector2 Line { get; private set; }
        public int Health { get; private set; }
        public int FoeHealth { get; private set; }
        public float Windup { get; private set; }
        public float Attack { get; private set; }
        public float Dash { get; private set; }
        public float Cooldown { get; private set; }
        public float Guard { get; private set; }
        public float GuardWait { get; private set; }
        public Outcome State { get; private set; }
        public Pattern Pattern { get; private set; }
        public float WarningDuration => Pattern==Pattern.Smash ? rules.windup : rules.tollWindup;
        public bool Finished => State==Outcome.Cleared || State==Outcome.Fallen;

        public Duel(DuelRules settings)
        {
            rules=settings;
            Player=new Vector2(-2.14f,-1.47f);
            Foe=-Player;
            Facing=(Foe-Player).normalized;
            Health=rules.health;
            FoeHealth=rules.foeHealth;
        }

        public Cue Step(float dt,Vector2 move,Vector2 aim,bool strike,bool dash,bool auto,bool guard=false)
        {
            if(dt<=0 || Finished) return Cue.None;
            if(State==Outcome.Waiting && !strike && !dash && !guard && move==Vector2.zero) return Cue.None;
            State=Outcome.Fighting;
            move=Vector2.ClampMagnitude(move,1);
            buffered=Mathf.Max(0,buffered-dt);
            chain=Mathf.Max(0,chain-dt);
            Stagger=Mathf.Max(0,Stagger-dt);
            Cooldown=Mathf.Max(0,Cooldown-dt);
            GuardWait=Mathf.Max(0,GuardWait-dt);
            Guard=Mathf.Max(0,Guard-dt);
            Attack=Mathf.Max(0,Attack-dt);
            recovery=Mathf.Max(0,recovery-dt);
            Cue events=Cue.None;
            if(dash && Cooldown<=0 && Dash<=0)
            {
                dodge=move!=Vector2.zero ? move.normalized : Facing;
                Dash=rules.dashDuration;
                Cooldown=rules.dashCooldown;
                Guard=0;
                CancelCut();
                events|=Cue.Dash;
            }
            else if(guard && GuardWait<=0 && Dash<=0)
            {
                Guard=rules.guardTime;
                GuardWait=rules.guardCooldown;
                CancelCut();
                events|=Cue.Guard;
            }
            bool immune=Dash>0;
            Move(dt,move,immune);
            Vector2 delta=Foe-Player;
            if(!immune && Guard<=0)
                events|=Sword(dt,move,aim,strike,auto,delta);
            else if(Guard>0) Facing=delta.normalized;
            if(FoeHealth>0) events|=Husk(dt,delta,immune);
            if(FoeHealth==0)
            {
                State=Outcome.Cleared;
                Windup=0;
            }
            else if(Health==0) State=Outcome.Fallen;
            return events;
        }

        void Move(float dt,Vector2 move,bool immune)
        {
            if(immune)
            {
                Player+=dodge*(rules.dashDistance*Mathf.Min(dt,Dash)/rules.dashDuration);
                Dash=Mathf.Max(0,Dash-dt);
                velocity=Vector2.zero;
            }
            else
            {
                float speed=rules.speed*(Guard>0 ? .52f:1);
                float rate=move==Vector2.zero ? rules.braking :
                    Vector2.Dot(velocity,move)<0 ? rules.reversing : rules.acceleration;
                velocity=Vector2.MoveTowards(velocity,move*speed,dt*rate);
                Player+=velocity*dt;
            }
            Player=Vector2.ClampMagnitude(Player,rules.radius);
            var away=Player-Foe;
            if(immune || away.sqrMagnitude>=1) return;
            var normal=away.sqrMagnitude>.0001f?away.normalized:-Facing;
            Player=Vector2.ClampMagnitude(Foe+normal,rules.radius);
            if((Player-Foe).sqrMagnitude<.99f)
                Player=Vector2.MoveTowards(Foe,Vector2.zero,1);
        }

        Cue Sword(float dt,Vector2 move,Vector2 aim,bool strike,bool auto,Vector2 delta)
        {
            bool close=delta.sqrMagnitude<=rules.reach*rules.reach;
            if(contact>0)
            {
                contact=Mathf.Max(0,contact-dt);
                if(contact>0) return Cue.None;
                Facing=cutDirection;
                float arc=rules.halfArc*(Cut==3?.60f:Cut==2?.85f:1);
                if(!close || Vector2.Dot(cutDirection,delta.normalized)<Mathf.Cos(arc*Mathf.Deg2Rad))
                    return Cue.None;
                FoeHealth=Mathf.Max(0,FoeHealth-rules.Power(Cut));
                // Committed tells keep their impact frame. Stagger only interrupts free movement.
                if(Cut==3 && Windup<=0)
                {
                    Stagger=rules.stagger;
                    Foe=Vector2.ClampMagnitude(Foe+cutDirection*.29f,rules.radius);
                }
                return Cue.Hit;
            }
            if(Attack>0 && Cut>0 && CutAge<rules.Lead(Cut)+.115f) return Cue.None;
            bool request=strike || buffered>0;
            Vector2 desired=strike ? aim : bufferedAim;
            Facing=request && desired!=Vector2.zero ? desired.normalized :
                auto || move==Vector2.zero ? delta.normalized : move.normalized;
            if(Attack>0 || !(request || auto && close)) return Cue.None;
            Cut=chain>0 && Cut<3 ? Cut+1 : 1;
            buffered=0;
            cutDirection=Facing;
            contact=rules.Lead(Cut);
            Attack=rules.Period(Cut);
            chain=Attack+rules.chainWindow;
            return Cue.Swing;
        }

        public bool InDanger(Vector2 point)
        {
            var offset=point-Threat;
            if(Pattern==Pattern.Smash) return offset.sqrMagnitude<=rules.enemyReach*rules.enemyReach;
            float along=Vector2.Dot(offset,Line);
            return along>=0 && along<=rules.tollLength &&
                Mathf.Abs(offset.x*Line.y-offset.y*Line.x)<=rules.tollWidth;
        }

        Cue Husk(float dt,Vector2 delta,bool immune)
        {
            if(Windup<=0)
            {
                if(recovery>0 || Stagger>0) return Cue.None;
                float start=next==Pattern.Smash ? rules.enemyReach*.83f : rules.tollLength*.83f;
                if(delta.magnitude>start)
                {
                    Foe=Vector2.MoveTowards(Foe,Player,rules.pursuit*dt);
                    return Cue.None;
                }
                Pattern=next;
                Threat=Foe;
                Line=delta.sqrMagnitude>.0001f ? -delta.normalized : Vector2.down;
                Windup=WarningDuration;
                return Pattern==Pattern.Smash ? Cue.Warn : Cue.Chime;
            }
            Windup=Mathf.Max(0,Windup-dt);
            if(Windup>0) return Cue.None;
            bool slam=Pattern==Pattern.Smash;
            next=slam ? Pattern.Toll : Pattern.Smash;
            recovery=rules.recovery;
            Cue result=slam ? Cue.Smash : Cue.Toll;
            if(immune || !InDanger(Player)) return result;
            if(slam && Guard>0)
            {
                Guard=0;
                recovery+=.32f;
                Stagger=rules.stagger;
                FoeHealth=Mathf.Max(0,FoeHealth-rules.riposteDamage);
                return result|Cue.Counter;
            }
            Health=Mathf.Max(0,Health-rules.foeDamage);
            return result|Cue.Hurt;
        }
    }
}
