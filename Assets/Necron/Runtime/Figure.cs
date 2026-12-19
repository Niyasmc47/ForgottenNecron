using UnityEngine;

namespace Necron
{
    public sealed class Figure : MonoBehaviour
    {
        public Transform body,blade,left,right,helm,swordArm,offArm,cloth;
        public MeshRenderer armor;
        public Transform sweep;
        public Transform[] trails;
        [System.NonSerialized] public Style Style;
        [System.NonSerialized] public Color Tone=Color.white;
        float phase,smash,flash,recoil,stride,follow;
        int reaction;
        MaterialPropertyBlock tint;
        static readonly int Tint=Shader.PropertyToID("_Tint");

        public void ResetPose()
        {
            phase=smash=flash=recoil=stride=follow=0;
            if(trails!=null) foreach(var trace in trails) trace.gameObject.SetActive(false);
        }

        static float Ramp(float start,float end,float age) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,age));

        public void Animate(Vector3 position,Vector3 direction,float dt,bool walking,
            bool slash,bool hit,float anticipation,float fall,float guard=0,float dash=0,
            float lead=.092f,int cut=0,float age=0,float stagger=0,Vector3 velocity=default)
        {
            bool hero=sweep!=null;
            if(slash && !hero) smash=.43f;
            if(hit) { flash=.078f; recoil=.27f; reaction=1-reaction; }
            transform.position=position;
            if(direction.sqrMagnitude>.001f && fall==0)
            {
                var target=Quaternion.LookRotation(direction);
                transform.rotation=dt==0 ? target :
                    Quaternion.Slerp(transform.rotation,target,1-Mathf.Exp(-(cut>0 && age<=lead?51:26)*dt));
            }
            float speed=hero ? velocity.magnitude/5.4f:walking?1:0;
            float loc=fall>0?0:1;
            phase+=dt*(3.12f+speed*(hero?13:8));
            stride=Mathf.MoveTowards(stride,Mathf.Clamp01(speed)*loc,dt*14);
            Vector3 travel=hero ? transform.InverseTransformDirection(velocity.normalized) : Vector3.forward;
            float step=Mathf.Sin(phase)*stride*(1-dash);
            float lift=Mathf.Abs(step)*.087f+Mathf.Sin(phase)*.027f;
            float flinch=Mathf.Sin(recoil/.27f*Mathf.PI);
            float brace=Mathf.Clamp01(guard*16);
            float heavy=Mathf.Clamp01(stagger*6);
            float kneel=Ramp(0,.44f,fall);
            float drop=Ramp(.21f,.94f,fall);
            float sign=reaction==0?-1:1;
            if(!hero)
            {
                lead=.075f;
                age=.43f-smash;
                cut=smash>0?3:0;
            }
            if(fall>0 || guard>0 || dash>0) cut=0;
            float release=cut==3?.43f:cut==2?.29f:.26f;
            float ease=cut==0 ? 0 : 1-Ramp(lead+.094f,lead+release,age);
            float prep=Ramp(0,lead*.61f,age)*ease;
            float cross=Ramp(lead*.56f,lead+.064f,age)*ease;
            float swing=prep-2*cross;
            float twist=cut==3?12*swing:(cut==2?-47:42)*swing;
            float down=cut==3?cross:0;
            float wind=cut==3?prep-cross:0;
            float weight=Ramp(lead*.48f,lead+.038f,age)*ease;
            float lunge=weight*(cut==3?.32f:.164f);
            body.localPosition=new Vector3(-.28f*drop,lift-dash*.19f-flinch*.094f-.23f*kneel-.074f*down,
                lunge-flinch*.165f);
            body.localRotation=Quaternion.Euler(6*stride+dash*34-anticipation*23-flinch*16+brace*9+
                down*24-wind*19+heavy*27+14*kneel,twist+step*6+flinch*sign*14,drop*87+flinch*sign*11);
            helm.localRotation=Quaternion.Euler(-lift*38-anticipation*12-twist*.125f+heavy*22,-twist*.72f,flinch*sign*11);
            for(int s=-1;s<=1;s+=2)
            {
                var boot=s==1?right:left;
                boot.localPosition=new Vector3(s*(.197f+.071f*kneel),Mathf.Max(0,-s*step)*.177f,
                    s*(dash*.29f+lunge*.65f-.23f*kneel))-travel*(step*s*.29f);
                boot.localRotation=Quaternion.Euler(s*step*21,-s*5,-s*drop*67);
            }
            follow=Mathf.Lerp(follow,twist,1-Mathf.Exp(-11*dt));
            cloth.localRotation=Quaternion.Euler(8+stride*21+dash*37+Mathf.Sin(phase)*5,follow*.48f,step*9);
            float shoulder=cut==3?-107*wind-34*down:-40*prep;
            swordArm.localRotation=Quaternion.Euler(-28+step*26-anticipation*98+shoulder+heavy*21,
                -19*cross,11+(cut==2?-29:28)*swing);
            offArm.localRotation=Quaternion.Euler(-32-step*23-brace*49+twist*.54f,-brace*19,-11-brace*14);
            // Radial cut, rising reverse, then overhand break. Angles are relative to the facing lock.
            Quaternion rest=Quaternion.Euler(33-anticipation*74+dash*78,0,hero?-23:-41)*Quaternion.Euler(0,hero?15:49,0);
            float fraction=prep>.001f?Mathf.Clamp01(cross/prep):0;
            float yaw=cut==1?Mathf.Lerp(97,-102,fraction):cut==2?Mathf.Lerp(-116,89,fraction):-12;
            float pitch=cut==1?Mathf.Lerp(72,101,fraction):cut==2?Mathf.Lerp(121,42,fraction):
                Mathf.Lerp(-48,119,Ramp(lead*.47f,lead+.036f,age));
            var motion=Quaternion.Euler(0,yaw,0)*Quaternion.Euler(pitch,0,0);
            var desired=Quaternion.Slerp(rest,motion,prep);
            blade.localRotation=Quaternion.Inverse(swordArm.localRotation)*
                Quaternion.Inverse(Quaternion.Euler(0,twist,0))*desired;
            bool casting=hero && (int)Style>=3;
            if(casting)
            {
                bool staff=Style==Style.Staff;
                body.localRotation=Quaternion.Euler(8*stride-12*swing,staff?30*swing:-21*prep,drop*87);
                swordArm.localRotation=Quaternion.Euler(-59-30*prep+12*cross,0,10);
                offArm.localRotation=Quaternion.Euler(-46-40*prep,23*prep,0);
                blade.localRotation=Quaternion.Inverse(swordArm.localRotation)*
                    Quaternion.Euler(staff?18+45*cross-38*prep:Style==Style.Bolt?-9*swing:0,0,staff?-16:0);
            }
            if(hero && trails!=null)
            {
                for(int i=0;i<trails.Length;i++)
                {
                    var trace=trails[i];
                    bool show=!casting && cut==i+1 && age>lead-.032f && age<lead+.16f;
                    trace.gameObject.SetActive(show);
                    if(!show) continue;
                    float u=Mathf.InverseLerp(lead-.032f,lead+.16f,age);
                    trace.localRotation=i==2 ? Quaternion.Euler(0,-9,0)*Quaternion.Euler(0,0,90) :
                        Quaternion.Euler(0,(i==0?1:-1)*(35-76*u),i==0?10:32);
                    trace.localScale=Vector3.one*((i==2?2.06f:2.43f)*(.8f+.2f*Mathf.Sin(u*Mathf.PI)));
                }
            }
            tint??=new MaterialPropertyBlock();
            tint.SetColor(Tint,flash>0?new Color(3.4f,1.95f,1.47f):Tone);
            armor.SetPropertyBlock(tint);
            smash=Mathf.Max(0,smash-dt);
            flash=Mathf.Max(0,flash-dt);
            recoil=Mathf.Max(0,recoil-dt);
        }
    }
}
