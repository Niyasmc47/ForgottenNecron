using UnityEngine;

namespace Necron
{
    public enum Outcome { Waiting, Fighting, Cleared, Fallen }
    public enum Pattern { Smash, Toll, Eclipse }

    [System.Flags]
    public enum Cue
    {
        None=0, Swing=1, Hit=2, Dash=4, Warn=8, Smash=16, Hurt=32,
        Guard=64, Counter=128, Toll=256, Chime=512, Fire=1024, Cast=2048
    }

    // Timers advance in bounded simulation steps. Damage and presentation share one impact event.
    public sealed partial class Duel
    {
        readonly DuelRules rules;
        Vector2 dodge, velocity, cutDirection;
        float contact, buffered, chain;
        Vector2 bufferedAim;
        public int Cut { get; private set; }
        public float Stagger => Focus.Daze;
        public Vector2 Velocity => velocity;
        public float CutAge => Period(Cut)-Attack;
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

        public Vector2 Player { get; private set; }
        public Vector2 Foe => Focus.At;
        public Vector2 Facing { get; private set; }
        public Vector2 Threat => Focus.Origin;
        public Vector2 Line => Focus.Aim;
        public int Health { get; private set; }
        public int FoeHealth => Focus.HP;
        public float Windup => Focus.Tell;
        public float Attack { get; private set; }
        public float Dash { get; private set; }
        public float Cooldown { get; private set; }
        public float Guard { get; private set; }
        public float GuardWait { get; private set; }
        public Outcome State { get; private set; }
        public Pattern Pattern => Focus.Pattern;
        public float WarningDuration => Duration(Focus);
        public int Dealt,Taken,Blocks;
        public bool Finished => State==Outcome.Cleared || State==Outcome.Fallen;

        public Duel(DuelRules settings):this(settings,null,null,0,0) {}

        public Cue Step(float dt,Vector2 move,Vector2 aim,bool strike,bool dash,bool auto,bool guard=false,bool skill=false)
        {
            if(dt<=0 || Finished) return Cue.None;
            if(State==Outcome.Waiting && !strike && !dash && !guard && !skill && move==Vector2.zero) return Cue.None;
            State=Outcome.Fighting;
            move=Vector2.ClampMagnitude(move,1);
            buffered=Mathf.Max(0,buffered-dt);
            chain=Mathf.Max(0,chain-dt);
            ChillTime=Mathf.Max(0,ChillTime-dt);
            grace-=dt; spacing-=dt;
            Ability=Mathf.Max(0,Ability-dt);
            foreach(var h in Mob)
            {
                if(h.Reserve>0)
                {
                    if((h.Reserve-=dt)<=0) Muster(h);
                    continue;
                }
                if(!h.Inactive && h.Venom>0)
                {
                    h.Venom-=dt; h.Tick-=dt;
                    if(h.Tick<=0) { Dealt+=Mathf.Min(3,h.HP); h.HP=Mathf.Max(0,h.HP-3); h.Tick=.5f; }
                }
                h.Daze=Mathf.Max(0,h.Daze-dt);
                h.Blast-=dt; h.Flash-=dt; h.Rest-=dt; h.Slow-=dt;
            }
            Cooldown=Mathf.Max(0,Cooldown-dt);
            GuardWait=Mathf.Max(0,GuardWait-dt);
            Guard=Mathf.Max(0,Guard-dt);
            Attack=Mathf.Max(0,Attack-dt);

            Cue events=Cue.None;
            if(dash && Cooldown<=0 && Dash<=0)
            {
                dodge=move!=Vector2.zero ? move.normalized : Facing;
                if(Loadout?.Gear.Owner==Role.Assassin)
                {
                    ambush=Loadout.Branch>0?1.4f:.85f;
                    if(Loadout.Branch<0) Health=Mathf.Min(Loadout.Life,Health+4);
                }
                Dash=rules.dashDuration;
                Cooldown=rules.dashCooldown/(Loadout?.DashRate??1);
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
            Select();
            if(skill) events|=Cast();
            Vector2 delta=Foe-Player;
            if(!immune && Guard<=0)
                events|=Sword(dt,move,aim,strike,auto,delta);
            else if(Guard>0) Facing=delta.normalized;
            Decay(dt);
            events|=Support(dt);
            events|=Fly(dt,immune);
            events|=Hazard(dt,immune);
            foreach(var h in Mob)
                if(!h.Inactive) events|=Think(h,dt,immune);
            if((events&Cue.Counter)!=0) Blocks++;
            if(Health==0) State=Outcome.Fallen;
            else if(!Select()) State=Outcome.Cleared;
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
                float speed=(Loadout?.Speed??rules.speed)*(Guard>0 ? .52f:1)*(ChillTime>0?.8f:1);
                float rate=move==Vector2.zero ? rules.braking :
                    Vector2.Dot(velocity,move)<0 ? rules.reversing : rules.acceleration;
                velocity=Vector2.MoveTowards(velocity,move*speed,dt*rate);
                Player+=velocity*dt;
            }
            Player=Walk(Player);
            if(immune) return;
            foreach(var h in Mob)
            {
                var away=Player-h.At;
                if(h.Inactive || away.sqrMagnitude>=1) continue;
                var normal=away.sqrMagnitude>.0001f?away.normalized:-Facing;
                Player=Walk(h.At+normal);
                if((Player-h.At).sqrMagnitude<.99f)
                    Player=Walk(Vector2.MoveTowards(h.At,Vector2.zero,1));
            }
        }

        Cue Sword(float dt,Vector2 move,Vector2 aim,bool strike,bool auto,Vector2 delta)
        {
            bool close=delta.sqrMagnitude<=Reach*Reach;
            if(contact>0)
            {
                contact=Mathf.Max(0,contact-dt);
                if(contact>0) return Cue.None;
                Facing=cutDirection;
                return Release();
            }
            if(Attack>0 && Cut>0 && CutAge<Lead(Cut)+.115f) return Cue.None;
            bool request=strike || buffered>0;
            Vector2 desired=strike ? aim : bufferedAim;
            Facing=request && desired!=Vector2.zero ? desired.normalized :
                auto || move==Vector2.zero ? delta.normalized : move.normalized;
            if(Attack>0 || !(request || auto && close)) return Cue.None;
            Cut=Loadout?.Ranged!=true && chain>0 && Cut<3 ? Cut+1 : 1;
            buffered=0;
            cutDirection=Facing;
            contact=Lead(Cut);
            Attack=Period(Cut);
            chain=Attack+rules.chainWindow;
            return Cue.Swing;
        }

        public bool InDanger(Vector2 point)=>Danger(Focus,point);
        public bool Danger(Hostile h,Vector2 point)
        {
            if(Room!=null && h.Pattern==Pattern.Toll && !Room.Visible(h.Origin,point)) return false;
            var offset=point-h.Origin;
            if(h.Pattern!=Pattern.Toll) return offset.magnitude<=Radius(h);
            float along=Vector2.Dot(offset,h.Aim);
            return along>=0 && along<=Length(h) &&
                Mathf.Abs(offset.x*h.Aim.y-offset.y*h.Aim.x)<=rules.tollWidth;
        }
        public float Radius(Hostile h)=>h.Kind==Kind.Smith && h.Pattern==Pattern.Smash?(h.Furious?4.6f:3.8f):h.Pattern==Pattern.Eclipse?2.4f:h.Boss?3.2f:rules.enemyReach;
        public float Length(Hostile h)=>h.Kind is Kind.Seer or Kind.Sniper or Kind.Cantor || h.Boss?16:rules.tollLength;
        public float Duration(Hostile h)=>Mathf.Max(.54f,(Room?.Threat.Tempo??1)*(h.Boss?(h.Pattern==Pattern.Eclipse?1.08f:.88f):
            h.Pattern==Pattern.Smash?rules.windup:rules.tollWindup));
        void Pursue(Hostile h,float dt)
        {
            Vector2 dir=(Player-h.At).normalized;
            foreach(var other in Mob)
                if(other!=h && !other.Inactive && (other.At-h.At).sqrMagnitude<2.25f)
                    dir+=(h.At-other.At).normalized*1.25f;
            if(Room!=null)
                foreach(var p in Room.Pillars)
                {
                    Vector2 diff=p-h.At;
                    if(diff.magnitude<2 && Vector2.Dot(dir,diff)>0)
                        dir+=Vector2.Perpendicular(diff.normalized)*(Vector2.Dot(dir,Vector2.Perpendicular(diff))<0?-1.4f:1.4f);
                }
            h.At=Walk(h.At+dir.normalized*(h.Speed*dt*(h.Slow>0?.55f:1)));
        }

        Cue Think(Hostile h,float dt,bool immune)
        {
            bool caster=h.Kind is Kind.Seer or Kind.Cantor;
            if(h.Kind==Kind.Cantor && (h.Chant-=dt)<=0)
            {
                foreach(var ally in Mob)
                    if(ally!=h && !ally.Inactive && Room.Visible(h.At,ally.At))
                    { ally.HP=Mathf.Min(ally.Max,ally.HP+18); ally.Flash=.18f; }
                foreach(var ally in Mob)
                    if(ally.Reserve>0) { Muster(ally); break; }
                h.Chant=4;
            }
            if(h.Kind==Kind.Charger) h.Next=Pattern.Toll;
            if(h.Kind==Kind.Reaper) h.Next=Pattern.Smash;
            if(h.Kind==Kind.Sniper) h.Next=Pattern.Toll;
            if(h.Kind==Kind.Warden) h.Next=Pattern.Eclipse;
            if(h.Tell<=0)
            {
                if(h.Rest>0 || h.Daze>0) return Cue.None;
                var delta=Player-h.At;
                if(h.Boss)
                {
                    h.Next=Plan(h);
                    if(h.Next==Pattern.Smash && delta.magnitude>3 && h.Rest< -2.25f) h.Next=Pattern.Eclipse;
                }
                float start=h.Kind==Kind.Sniper?11:h.Next==Pattern.Eclipse?16:h.Boss && h.Next==Pattern.Smash?2.9f:caster?9:h.Next==Pattern.Smash?rules.enemyReach*.83f:Length(h)*.83f;
                if(delta.magnitude>start || Room!=null && !Room.Visible(h.At,Player))
                {
                    Pursue(h,dt);
                    return Cue.None;
                }
                if(spacing>0) return Cue.None;
                spacing=Room==null?.51f:.64f;
                h.Pattern=caster?Pattern.Toll:h.Next;
                h.Origin=h.Pattern==Pattern.Eclipse?Player:h.At;
                h.Aim=delta.sqrMagnitude>.0001f?delta.normalized:Vector2.down;
                h.Tell=Duration(h);
                return h.Pattern==Pattern.Smash?Cue.Warn:Cue.Chime;
            }
            h.Tell=Mathf.Max(0,h.Tell-dt);
            if(h.Tell>0) return Cue.None;
            h.Blast=.126f;
            bool slam=h.Pattern==Pattern.Smash;
            h.Next=slam && h.Kind!=Kind.Hound?Pattern.Toll:Pattern.Smash;
            h.Rest=(h.Furious?.48f:caster?1.48f:h.Kind==Kind.Reaper?.62f:rules.recovery)*(Room?.Threat.Delay??1);
            if((h.Kind==Kind.Charger || h.Kind==Kind.Smith) && h.Pattern==Pattern.Toll)
            {
                for(int step=0;step<(h.Kind==Kind.Smith?(h.Furious?53:40):25);step++)
                {
                    var next=h.At+h.Aim*.2f;
                    if((next-Walk(next)).sqrMagnitude>.001f) break;
                    h.At=next;
                }
                h.Rest+=.32f;
            }
            if(h.Boss) BossAction(h);
            if(caster)
            {
                Launch(h.At,h.Aim,h.Harm,true,false,h.Elite==Trait.Chilling?Element.Frost:Element.Fire);
                return Cue.Toll;
            }
            Cue result=slam?Cue.Smash:Cue.Toll;
            if(immune || !Danger(h,Player)) return result;
            if(slam && Guard>0)
            {
                Guard=0;
                h.Rest+=.32f;
                Damage(h,rules.riposteDamage,rules.stagger);
                if(Loadout?.Gear.Owner==Role.Vanguard) Health=Mathf.Min(Loadout.Life,Health+(Loadout.Branch<0?14:8));
                return result|Cue.Counter;
            }
            var hit=Hurt(h.Harm,false);
            if(hit==Cue.Hurt && h.Elite==Trait.Chilling) ChillTime=1.1f;
            return result|hit;
        }
    }
}
