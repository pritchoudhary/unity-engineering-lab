using System;
namespace EngineeringLab.CollisionResponse
{
    // Explicit event-time contact laws. No Rigidbody or PhysX integration is implied.
    public static class CollisionModel
    {
        [Serializable] public struct Setup { public double height,restitution,friction,angle,speed,massA,massB; }
        public struct Frame { public double time,x,y,vA,vB; public int hits; }
        public struct Evidence { public double rebound,retained,stopTime,stopDistance,acceleration,momentumBefore,momentumAfter,kineticBefore,kineticAfter,velocityA,velocityB; public bool accepted; }
        public const double Gravity=9.81;
        public static Setup Defaults() => new Setup {height=1.6,restitution=.4,friction=.35,angle=8,speed=3,massA=2,massB=2};
        public static Setup Stress(int kind) { var o=Defaults();if(kind==0)o.restitution=.95;else if(kind==1)o.friction=.05;else{o.massB=8;o.restitution=.9;}return o; }
        public static Setup Reference(Setup o){o.restitution=.4;o.friction=.35;o.massB=2;return o;}
        static bool Finite(double x)=>!double.IsNaN(x)&&!double.IsInfinity(x);
        public static bool Valid(Setup o)=>Finite(o.height)&&Finite(o.restitution)&&Finite(o.friction)&&Finite(o.angle)&&Finite(o.speed)&&Finite(o.massA)&&Finite(o.massB)&&o.height>=.2&&o.height<=3&&o.restitution>=0&&o.restitution<=1&&o.friction>=0&&o.friction<=1&&o.angle>=0&&o.angle<=25&&o.speed>=0&&o.speed<=5&&o.massA>=.25&&o.massA<=8&&o.massB>=.25&&o.massB<=8;
        public static Frame Sample(int kind,Setup o,double time)
        {
            if(kind<0||kind>2||!Valid(o)||!Finite(time)||time<0||time>4)throw new ArgumentOutOfRangeException("Use bounded settings, a known application and time 0–4 seconds.");
            var f=new Frame {time=time};
            if(kind==0){double y=o.height,v=0,left=time;int hits=0;while(left>1e-10&&hits<64){double hit=(v+Math.Sqrt(v*v+2*Gravity*y))/Gravity;if(left<hit){y+=v*left-.5*Gravity*left*left;v-=Gravity*left;left=0;}else{left-=hit;v=-o.restitution*(v-Gravity*hit);y=0;hits++;if(v<.015){v=0;left=0;}}}f.y=Math.Max(0,y);f.vA=v;f.hits=hits;return f;}
            if(kind==1){double theta=o.angle*Math.PI/180,drive=Gravity*Math.Sin(theta),normal=Gravity*Math.Cos(theta),a=drive-o.friction*normal;if(o.speed==0&&drive<=(o.friction+.1)*normal)return f;double stop=a<0?o.speed/-a:double.PositiveInfinity,t=Math.Min(time,stop);f.x=o.speed*t+.5*a*t*t;f.vA=Math.Max(0,o.speed+a*t);f.hits=time>=stop?1:0;return f;}
            double tc=o.speed>0?2/o.speed:double.PositiveInfinity,afterA=(o.massA-o.restitution*o.massB)*o.speed/(o.massA+o.massB),afterB=(1+o.restitution)*o.massA*o.speed/(o.massA+o.massB);
            f.x=-2.2+o.speed*Math.Min(time,tc)+(time>tc?afterA*(time-tc):0);f.y=.6+(time>tc?afterB*(time-tc):0);f.vA=time>=tc?afterA:o.speed;f.vB=time>=tc?afterB:0;f.hits=time>=tc?1:0;return f;
        }
        public static Evidence Evaluate(int kind,Setup o)
        {
            var final=Sample(kind,o,4);var e=new Evidence();
            if(kind==0){e.rebound=o.restitution*o.restitution*o.height;e.retained=o.restitution*o.restitution;e.accepted=e.rebound<=.35;}
            else if(kind==1){e.acceleration=Gravity*(Math.Sin(o.angle*Math.PI/180)-o.friction*Math.Cos(o.angle*Math.PI/180));e.stopTime=o.speed==0&&final.x==0?0:e.acceleration<0?o.speed/-e.acceleration:double.PositiveInfinity;e.stopDistance=o.speed==0&&final.x==0?0:e.acceleration<0?o.speed*o.speed/(-2*e.acceleration):double.PositiveInfinity;e.accepted=e.stopTime<=4&&e.stopDistance<=2.5;}
            else{e.velocityA=final.vA;e.velocityB=final.vB;e.momentumBefore=o.massA*o.speed;e.momentumAfter=o.massA*final.vA+o.massB*final.vB;e.kineticBefore=.5*o.massA*o.speed*o.speed;e.kineticAfter=.5*o.massA*final.vA*final.vA+.5*o.massB*final.vB*final.vB;e.accepted=final.hits==1&&final.vA>=0&&final.vB>=1.5&&final.vB<=3;}
            return e;
        }
        public static int Checks()
        {
            int checks=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);checks++;};var d=Defaults();
            foreach(double r in new[]{0,.2,.4,.8,1}){var o=d;o.restitution=r;double hit=Math.Sqrt(2*o.height/Gravity);var f=Sample(0,o,hit+r*hit);check(Math.Abs(f.y-r*r*o.height)<1e-8,"Exact rebound apex");}
            var zero=d;zero.restitution=0;check(Sample(0,zero,4).y==0&&Sample(0,zero,4).vA==0,"Inelastic resting contact");
            var horizontal=d;horizontal.angle=0;check(Math.Abs(Evaluate(1,horizontal).stopDistance-horizontal.speed*horizontal.speed/(2*horizontal.friction*Gravity))<1e-9,"Friction stopping distance");check(Sample(1,horizontal,4).vA==0,"No friction reversal");
            var rest=d;rest.speed=0;check(Sample(1,rest,4).x==0,"Static threshold");
            for(int kind=0;kind<3;kind++){check(Evaluate(kind,d).accepted,"Default practical task");check(!Evaluate(kind,Stress(kind)).accepted,"Repeatable failure");for(int i=0;i<=480;i++){var f=Sample(kind,d,i/120d);check(Finite(f.x)&&Finite(f.y)&&Finite(f.vA)&&Finite(f.vB),"Finite trace");}}
            foreach(double a in new[]{.25,1,8})foreach(double b in new[]{.25,2,8})foreach(double r in new[]{0,.4,1}){var o=d;o.massA=a;o.massB=b;o.restitution=r;var e=Evaluate(2,o);check(Math.Abs(e.momentumAfter-e.momentumBefore)<1e-8,"Equal opposite impulse / momentum");check(e.kineticAfter<=e.kineticBefore+1e-9,"No energy creation");}
            var bad=d;bad.massA=0;check(!Valid(bad),"Reject zero mass");return checks;
        }
    }
}
