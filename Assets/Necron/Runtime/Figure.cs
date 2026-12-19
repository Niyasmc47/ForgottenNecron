using UnityEngine;

namespace Necron
{
    public sealed class Figure : MonoBehaviour
    {
        public Transform body, blade, left, right, helm, swordArm, offArm, cloth;
        public MeshRenderer armor;
        public Transform sweep;
        float phase, swing, flash, recoil, stride, follow, duration;
        MaterialPropertyBlock tint;
        static readonly int Tint=Shader.PropertyToID("_Tint");

        public void ResetPose()
        {
            phase=swing=flash=recoil=stride=follow=0;
            if(sweep) sweep.gameObject.SetActive(false);
        }

        public void Animate(Vector3 position,Vector3 direction,float dt,bool walking,
            bool slash,bool hit,float anticipation,float fall,float guard=0,float dash=0,float lead=.102f)
        {
            bool hero=sweep!=null;
            if(slash) { duration=lead+.31f; swing=duration; }
            if(hit) { flash=.072f; recoil=.24f; }
            if(guard>0 || dash>0 || fall>0) swing=0;
            transform.position=position;
            if(direction.sqrMagnitude>.001f)
            {
                var target=Quaternion.LookRotation(direction);
                transform.rotation=slash || dt==0 ? target :
                    Quaternion.Slerp(transform.rotation,target,1-Mathf.Exp(-32*dt));
            }
            phase+=dt*(walking?15:3.3f);
            stride=Mathf.MoveTowards(stride,walking?1:0,dt*11);
            float step=Mathf.Sin(phase)*stride*(1-fall);
            float lift=Mathf.Abs(step)*.078f+Mathf.Sin(phase)*.022f;
            float age=duration-swing;
            float prep=swing>0 ? Mathf.Clamp01(age/Mathf.Max(.001f,lead)) : 0;
            float cut=swing>0 ? Mathf.SmoothStep(0,1,(age-lead+.043f)/.133f) : 0;
            float ease=Mathf.SmoothStep(0,1,swing/.19f);
            float twist=(prep*36-cut*82)*ease;
            float flinch=Mathf.Sin(recoil/.24f*Mathf.PI);
            float brace=Mathf.Clamp01(guard*12);
            float back=Mathf.Sin(fall*Mathf.PI*.5f);
            body.localPosition=new Vector3(0,lift-dash*.19f-flinch*.084f-fall*.23f,-flinch*.17f);
            body.localRotation=Quaternion.Euler(5*stride+dash*29-anticipation*23-flinch*16+brace*9,
                twist+step*6,back*84);
            helm.localRotation=Quaternion.Euler(-lift*36-anticipation*10,-twist*.82f,flinch*9);
            left.localPosition=new Vector3(-.19f,Mathf.Max(0,step)*.18f,step*.25f-dash*.24f);
            right.localPosition=new Vector3(.19f,Mathf.Max(0,-step)*.18f,-step*.25f+dash*.22f);
            left.localRotation=Quaternion.Euler(-step*18,0,fall*56);
            right.localRotation=Quaternion.Euler(step*18,0,fall*-48);
            follow=Mathf.Lerp(follow,twist,1-Mathf.Exp(-11*dt));
            cloth.localRotation=Quaternion.Euler(6+stride*20+dash*37+Mathf.Sin(phase)*5,follow*.48f,step*9);
            swordArm.localRotation=Quaternion.Euler(-27+step*26-anticipation*93-prep*41*ease,
                -cut*29*ease,11+prep*35*ease);
            offArm.localRotation=Quaternion.Euler(-32-step*23-brace*49,-brace*19,-11-brace*14);
            var bladeDirection=Quaternion.Euler(0,twist*1.37f,0)*
                Quaternion.Euler(31+54*ease-anticipation*70+dash*90,0,-21);
            blade.localRotation=Quaternion.Inverse(swordArm.localRotation)*bladeDirection;
            if(hero)
            {
                bool visible=swing>0 && age>lead-.025f && age<lead+.17f;
                sweep.gameObject.SetActive(visible);
                sweep.localRotation=Quaternion.Euler(0,18-36*cut,-9);
            }
            tint??=new MaterialPropertyBlock();
            tint.SetColor(Tint,flash>0?new Color(2.8f,1.8f,1.5f):Color.white);
            armor.SetPropertyBlock(tint);
            swing=Mathf.Max(0,swing-dt);
            flash=Mathf.Max(0,flash-dt);
            recoil=Mathf.Max(0,recoil-dt);
        }
    }
}
