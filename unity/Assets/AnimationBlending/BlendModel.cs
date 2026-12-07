using UnityEngine;
namespace EngineeringLab.AnimationBlending  {
    public enum BlendJob  {
        Gait, Aim, Reaction
    }
    [System.Serializable] public class BlendSettings  {
        public BlendJob job;
        public float weight=.5f, angle=40, lean=20,kick=-30;
        public bool safe=true;
        public void Defaults(BlendJob j) {
            job=j;
            weight=j==BlendJob.Gait?.5f:j==BlendJob.Aim?1:.8f;
            angle=40;
            lean=20;
            kick=-30;
            safe=true;
        }
    }
    public static class BlendModel  {
        public static readonly string[] Paths= {
            "leftX","leftY","rightX","rightY","hipY","UpperBody/torso","UpperBody/arm"
        }
        ;
        static readonly float[,] Frames= {
            {
                -.3f,0,.3f,0,1.2f,0,-10
            }
            , {
                0,.25f,0,0,1.25f,-5,15
            }
            , {
                .3f,0,-.3f,0,1.2f,0,10
            }
            , {
                0,0,0,.25f,1.25f,5,-15
            }
            , {
                -.3f,0,.3f,0,1.2f,0,-10
            }
        }
        ;
        public static float[] Clip(float time,bool run=false) {
            float p=Mathf.Repeat(time,1)*4;
            int i=Mathf.FloorToInt(p);
            var a=new float[7];
            for(int j=0;j<7;j++) {
                a[j]=Mathf.Lerp(Frames[i,j],Frames[i+1,j],p-i);
                if(run)a[j]=j<4?a[j]*(j%2==0?1.6f:1.8f):j==4?1.2f+(a[j]-1.2f)*2:a[j]*1.4f;
            }
            return a;
        }
        public static float Envelope(float t) {
            return t<=.15f?t/.15f:t<=.75f?1-(t-.15f)/.6f:0;
        }
        public static float[] Sample(BlendSettings s,float t,bool reference) {
            var a=Clip(t);
            if(s.job==BlendJob.Gait) {
                var b=Clip(s.safe||reference?t:t/.6f,true);
                for(int j=0;j<7;j++)a[j]=Mathf.Lerp(a[j],b[j],s.weight);
            }
            else if(s.job==BlendJob.Aim) {
                float[] b= {
                    -.2f,0,.2f,0,1.2f,0,s.angle
                }
                ;
                for(int j=0;j<7;j++)if(j>=5||(!s.safe&&!reference))a[j]=Mathf.Lerp(a[j],b[j],reference?1:s.weight);
            }
            else  {
                a[5]+=s.lean;
                float d=s.kick*Envelope(t);
                a[5]=s.safe||reference?a[5]+s.weight*d:Mathf.Lerp(a[5],d,s.weight);
            }
            return a;
        }
    }
}
