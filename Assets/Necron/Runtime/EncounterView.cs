using UnityEngine;

namespace Necron
{
    // Allocated once for the widest authored wave. Keep the scene's original first actor.
    sealed class EncounterView
    {
        readonly Vault v;
        readonly Figure[] actors;
        readonly Transform[][] signals;
        readonly Transform[] posts=new Transform[4], shots=new Transform[36];
        readonly Transform cloud,trap,crown, twin, pulse, companion, pool;
        readonly Mesh helm, blade, dart;
        readonly float[] falls=new float[Patrol.Limit], flashes=new float[Patrol.Limit];
        float cast;
        static Vector3 W(Vector2 p)=>new(p.x,0,p.y);
        static Transform Copy(Transform source)
        {
            var t=Object.Instantiate(source);
            t.gameObject.SetActive(false);
            return t;
        }
        public EncounterView(Vault vault)
        {
            v=vault;
            actors=new Figure[Patrol.Limit];
            signals=new Transform[actors.Length][];
            actors[0]=v.husk;
            signals[0]=new[]{v.ring,v.danger,v.charge,v.lane,v.lineFill};
            for(int i=1;i<actors.Length;i++)
            {
                actors[i]=Object.Instantiate(v.husk);
                signals[i]=System.Array.ConvertAll(signals[0],Copy);
            }
            crown=Copy(v.husk.helm);
            crown.SetParent(v.husk.helm,false);
            crown.localPosition=Vector3.zero;
            crown.GetComponent<MeshFilter>().sharedMesh=v.relics[5];
            var hero=v.keeper;
            helm=hero.helm.GetComponent<MeshFilter>().sharedMesh;
            blade=hero.blade.GetComponent<MeshFilter>().sharedMesh;
            twin=Copy(hero.blade);
            twin.SetParent(hero.offArm,false);
            twin.localPosition=hero.blade.localPosition;
            twin.GetComponent<MeshFilter>().sharedMesh=v.relics[1];
            for(int i=0;i<posts.Length;i++)
            {
                posts[i]=Copy(hero.blade);
                posts[i].GetComponent<MeshFilter>().sharedMesh=v.relics[8];
                posts[i].rotation=Quaternion.identity;
            }
            dart=new Mesh{name="Feathered arrow"};
            dart.vertices=new Vector3[]{new(0,0,0),new(-1,0,.36f),new(1,0,.36f),
                new(-.24f,0,.34f),new(.24f,0,.34f),new(-.12f,0,1),new(.12f,0,1),
                new(0,0,.67f),new(-.72f,0,1),new(.72f,0,1)};
            dart.triangles=new[]{0,1,2,3,4,5,4,6,5,7,8,9};
            for(int i=0;i<shots.Length;i++)
            {
                shots[i]=Copy(v.dashTrail);
                shots[i].GetComponent<MeshFilter>().sharedMesh=dart;
            }
            cloud=Copy(v.danger); cloud.localScale=Vector3.one*2.4f;
            trap=Copy(v.ward); trap.localScale=Vector3.one*2;
            pool=Copy(v.danger);
            pool.localScale=Vector3.one*2.5f;
            pulse=Copy(v.ward);
            companion=Copy(hero.blade);
            Reset(v.Match);
        }

        public void Dispose()=>Object.Destroy(dart);

        public void Reset(Duel d)
        {
            var k=d.Loadout;
            int id=k?.Model??0;
            companion.GetComponent<MeshFilter>().sharedMesh=v.relics[k?.Hunter==true?7:8];
            companion.gameObject.SetActive(false);
            var f=v.keeper;
            f.Tone=k?.Gear.Owner switch {
                Role.Assassin=>new Color(1.32f,.52f,.67f),Role.Engineer=>new Color(1.35f,1.1f,.62f),
                Role.Necromancer=>new Color(.63f,1.15f,.73f),Role.Arcanist=>new Color(1.5f,.67f,2),_=>Color.white};
            f.blade.localScale=k?.Gear.Style switch {
                Style.Greatsword=>new Vector3(1.8f,1.34f,1.4f),Style.Wand=>Vector3.one*.67f,
                Style.Mortar=>Vector3.one*1.48f,Style.Longbow=>Vector3.one*1.28f,_=>Vector3.one};
            f.Style=(Style)id;
            f.blade.GetComponent<MeshFilter>().sharedMesh=id==0?blade:v.relics[id-1];
            f.helm.GetComponent<MeshFilter>().sharedMesh=id<3?helm:v.relics[id==5?7:6];
            f.offArm.Find("Ward").gameObject.SetActive(id==0 || id==1);
            twin.gameObject.SetActive(id==2);
            crown.gameObject.SetActive(d.Mob[0].Boss);
            for(int i=0;i<actors.Length;i++)
            {
                falls[i]=flashes[i]=0;
                foreach(var t in signals[i]) t.gameObject.SetActive(false);
                var a=actors[i];
                a.gameObject.SetActive(i<d.Mob.Length);
                if(i>=d.Mob.Length) continue;
                a.ResetPose();
                var kind=d.Mob[i].Kind;
                a.transform.localScale=Vector3.one*(kind switch {
                    Kind.Reaper=>.82f,Kind.Charger=>1.14f,Kind.Bulwark=>1.33f,Kind.Hound=>.73f,Kind.Seer=>.92f,Kind.Sentinel=>1.25f,Kind.Regent=>1.52f,_=>1});
                a.blade.GetComponent<MeshFilter>().sharedMesh=kind==Kind.Seer?v.relics[4]:
                    kind==Kind.Hound?v.relics[1]:v.huskWeapon;
                a.blade.localScale=Vector3.one;
                a.Tone=d.Mob[i].Elite!=Trait.None?new Color(2,1,.38f):
                    kind==Kind.Cantor?new Color(.54f,2,.6f):kind==Kind.Reaper?new Color(2,.4f,.72f):
                    kind==Kind.Bulwark?new Color(.69f,1.4f,1.5f):kind==Kind.Seer?new Color(.56f,1.28f,3):kind==Kind.Regent?new Color(2,1.3f,.65f):Color.white;
                if(d.Mob[i].Boss)
                {
                    int j=d.Mob[i].BossId;
                    crown.GetComponent<MeshFilter>().sharedMesh=v.relics[Regents.Masks[j]];
                    a.blade.GetComponent<MeshFilter>().sharedMesh=j==0?v.huskWeapon:v.relics[Regents.Weapons[j]];
                    a.blade.localScale=Vector3.one*(j==3?1.85f:1.2f);
                    a.transform.localScale=j switch {1=>new(1.14f,1.58f,1.1f),2=>new(1.88f,1.34f,1.7f),
                        3=>new(1.8f,1.72f,1.8f),4=>new(1.2f,1.96f,1.21f),_=>Vector3.one*1.52f};
                    a.Tone=j switch {1=>new(.52f,1.25f,2.5f),2=>new(1.1f,1.9f,.6f),
                        3=>new(2,.72f,.39f),4=>new(1.63f,.76f,2.4f),_=>a.Tone};
                }
            }
            for(int i=0;i<posts.Length;i++)
            {
                bool show=d.Room!=null && d.Room.Bounds.width==0 && i<d.Room.Pillars.Length;
                posts[i].gameObject.SetActive(show);
                if(show) posts[i].position=W(d.Room.Pillars[i]);
            }
            cast=0;
        }

        public void Draw(Duel d,float dt,Cue events)
        {
            cloud.gameObject.SetActive(d.CloudTime>0 && !d.Finished);
            if(d.CloudTime>0) cloud.position=W(d.Cloud)+Vector3.up*.09f;
            trap.gameObject.SetActive(d.TrapTime>0 && !d.Finished);
            if(d.TrapTime>0) trap.position=W(d.Trap)+Vector3.up*.06f;
            pool.gameObject.SetActive(d.PoolTime>0 && !d.Finished);
            if(d.PoolTime>0) pool.position=W(d.Pool)+Vector3.up*.08f;
            companion.gameObject.SetActive(d.Summoned);
            if(d.Summoned)
            {
                bool flying=d.Loadout.Hunter;
                companion.position=W(d.Ally)+Vector3.up*(flying?1+Mathf.Sin(Time.time*5)*.17f:0);
                companion.rotation=Quaternion.LookRotation(W(d.Foe-d.Ally)+Vector3.forward*.001f);
            }
            if((events&Cue.Cast)!=0) cast=.36f;
            pulse.gameObject.SetActive(cast>0);
            if(cast>0)
            {
                pulse.position=W(d.Pulse)+Vector3.up*.13f;
                pulse.localScale=Vector3.one*((d.Loadout.Gear.Owner==Role.Ranger?1.6f+d.Loadout.SkillRank*.2f:d.Loadout.Area)*(1-cast*cast*7));
                cast-=dt;
            }
            if(cast>0)
                v.keeper.offArm.localRotation=Quaternion.Euler(-80-45*Mathf.Sin(cast*8),-15,0);
            twin.localRotation=v.keeper.blade.localRotation;
            for(int j=0;j<shots.Length;j++)
            {
                var m=d.Shots[j];
                var t=shots[j];
                bool on=m.Left>0 && !d.Finished;
                if(t.gameObject.activeSelf!=on) t.gameObject.SetActive(on);
                if(!on) continue;
                t.position=W(m.At)+Vector3.up*.85f;
                t.rotation=Quaternion.LookRotation(-W(m.Velocity));
                t.localScale=m.Enemy?new(.23f,1,.86f):new(.14f,1,1.1f);
                var paint=m.Enemy?v.ring:m.Element switch
                {
                    Element.Fire=>v.charge, Element.Shadow=>v.lane, Element.Poison=>v.dashTrail,
                    Element.Shock=>v.impact, _=>v.ward
                };
                t.GetComponent<Renderer>().sharedMaterial=paint.GetComponent<Renderer>().sharedMaterial;
            }
            for(int i=0;i<d.Mob.Length;i++)
            {
                var h=d.Mob[i];
                var actor=actors[i];
                actor.gameObject.SetActive(h.Reserve<=0);
                if(h.Reserve>0) continue;
                if(h.Dead) falls[i]=Mathf.Min(1,falls[i]+dt*2.4f);
                float progress=h.Tell>0?1-h.Tell/d.Duration(h):0;
                bool release=h.Blast>.10f && h.Tell==0 && !h.Dead && (events&(Cue.Smash|Cue.Toll))!=0;
                if(release) flashes[i]=.12f;
                actor.Animate(W(h.At),W(h.Tell>0?h.Aim:d.Player-h.At),dt,
                    h.Rest<=0 && h.Tell<=0 && !h.Dead && d.State==Outcome.Fighting,release,
                    h.Flash>0 && (events&(Cue.Hit|Cue.Counter))!=0,progress,falls[i],lead:0,stagger:h.Daze);
                var s=signals[i];
                bool show=!d.Finished && !h.Dead && (h.Tell>0 || flashes[i]>0);
                bool circle=h.Pattern!=Pattern.Toll;
                for(int j=0;j<s.Length;j++)
                {
                    bool on=show && circle==(j<3);
                    if(s[j].gameObject.activeSelf!=on) s[j].gameObject.SetActive(on);
                    if(!on) continue;
                    s[j].position=W(h.Origin)+Vector3.up*(.084f+j*.008f);
                    float fill=flashes[i]>0?1:progress;
                    if(circle) s[j].localScale=Vector3.one*(d.Radius(h)*(j==2?fill:1));
                    else
                    {
                        s[j].rotation=Quaternion.LookRotation(W(h.Aim));
                        s[j].localScale=new Vector3(v.rules.tollWidth,1,d.Length(h)*(j==4?fill:1));
                    }
                }
                flashes[i]-=dt;
            }
        }
    }
}
