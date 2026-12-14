using UnityEngine;

namespace EngineeringLab.Tactical
{
    // Original modelled environments. Decorative geometry has no hidden collision or model authority.
    static class TacticalSetDressing
    {
        static Transform Prop(Transform p,string name,Vector3 pos,Vector3 scale,Material m,PrimitiveType type=PrimitiveType.Cube)
        {
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());return o.transform;
        }
        static void Rock(Transform p,Vector3 pos,float size,Material m)
        {var r=Prop(p,"Basalt escarpment",pos,new Vector3(size,size*.65f,size*.8f),m);r.localRotation=Quaternion.Euler(0,23+pos.x*11,12);}
        static void Lamp(Transform p,Vector3 pos,Material steel,Material glow)
        {Prop(p,"Service light post",pos+Vector3.up*.7f,new Vector3(.08f,1.4f,.08f),steel);Prop(p,"Illuminated cap",pos+Vector3.up*1.43f,new Vector3(.25f,.07f,.25f),glow);}
        public static void Dress(Transform p,int kind,int job,Material steel,Material wood,Material white,Material water,Material[] palette)
        {
            var environment=new GameObject("Authored environment / decorative only").transform;environment.SetParent(p,false);
            if(kind==0){
                for(int i=0;i<7;i++){float x=-.6f+i*1.85f;Rock(environment,new Vector3(x,-.15f,9.05f),.6f+(i%3)*.22f,steel);}
                for(int i=0;i<5;i++)Rock(environment,new Vector3(-1.15f,-.2f,i*1.9f),.55f+(i%2)*.3f,steel);
                if(job==0){
                    var mast=Prop(environment,"Relay instrument tower",new Vector3(10,.9f,4),new Vector3(.38f,1.8f,.38f),steel);
                    for(int i=0;i<3;i++){var panel=Prop(environment,"Solar array",new Vector3(9.5f+i*.4f,.7f,6.8f),new Vector3(.3f,.05f,.9f),water);panel.localRotation=Quaternion.Euler(-22,0,0);}
                    Lamp(environment,new Vector3(.2f,0,4.8f),steel,palette[1]);
                }
                if(job==1){for(int i=0;i<4;i++)Prop(environment,"Orchard irrigation trough",new Vector3(9.4f,.09f,1+i*1.8f),new Vector3(.14f,.12f,1.2f),water);}
                if(job==2){for(int i=0;i<4;i++)Prop(environment,"Corridor structural rib",new Vector3(5,1.7f,1.2f+i*1.6f),new Vector3(.95f,.09f,.09f),steel);}
            }
            if(kind==1){
                // Depot markings and barrier hardware communicate a training lane, not an abstract test board.
                for(int i=0;i<9;i++)Prop(environment,"Loading-lane dash",new Vector3(1+i,.075f,.12f),new Vector3(.42f,.015f,.045f),white);
                for(var z=0;z<3;z++){Prop(environment,"Stacked freight pallet",new Vector3(-.65f,.13f,5+z*.8f),new Vector3(.65f,.23f,.6f),wood);}
                Lamp(environment,new Vector3(-.5f,0,-.3f),steel,palette[4]);Lamp(environment,new Vector3(10.5f,0,8.4f),steel,palette[4]);
                foreach(var wall in CoverModel.Walls(job)){
                    for(int k=0;k<2;k++)Prop(environment,"Barrier anchor",new Vector3((float)wall.x+(k==0?-.3f:.3f)*(float)wall.w,.15f,(float)wall.z),new Vector3(.13f,.25f,(float)wall.d+.13f),steel);
                    Prop(environment,"Barrier top cap",new Vector3((float)wall.x,2.02f,(float)wall.z),new Vector3((float)wall.w+.06f,.06f,(float)wall.d+.06f),white);
                }
            }
            if(kind==2){
                for(int i=0;i<4;i++)Rock(environment,new Vector3(-.7f,-.1f,2+i*1.9f),.65f,steel);
                if(job==0){for(int i=0;i<5;i++)Prop(environment,"Formation training stripe",new Vector3(3+i,.08f,4),new Vector3(.045f,.015f,5),white);}
                if(job==1){for(int i=0;i<9;i++)Prop(environment,"Bridge deck plank",new Vector3(3.6f+i*.35f,.24f,2),new Vector3(.29f,.03f,1.25f),wood);for(int side=0;side<2;side++){Prop(environment,"Bridge rail",new Vector3(5,.65f,side==0?1.3f:2.7f),new Vector3(3,.06f,.07f),steel);}}
                if(job==2){Prop(environment,"Rally shelter roof",new Vector3(9,1.9f,8.4f),new Vector3(2.5f,.1f,1.2f),white);for(int i=0;i<2;i++)Prop(environment,"Rally shelter support",new Vector3(8+i*2,.9f,8.4f),new Vector3(.1f,1.8f,.1f),steel);}
            }
            if(kind==3){
                // Knowledge-sensitive walls remain owned by TacticalLab; no decorative wall reveals hidden rooms.
                for(int i=0;i<5;i++)Prop(environment,"Perimeter foundation",new Vector3(i*2.4f,-.23f,8.8f),new Vector3(2.25f,.26f,.22f),steel);
                Lamp(environment,new Vector3(-.55f,0,4),steel,palette[4]);
            }
            if(kind==4){
                for(int i=0;i<8;i++){float angle=i*Mathf.PI/4;Rock(environment,new Vector3(Mathf.Cos(angle)*8.3f,-.25f,Mathf.Sin(angle)*6.6f),.45f+(i%3)*.15f,steel);}
                if(job==1){Prop(environment,"Habitat solar canopy",new Vector3(6.5f,.35f,-4),new Vector3(.9f,.06f,1.1f),water);}
                if(job==2){for(int i=0;i<10;i++)Prop(environment,"Marsh reed cluster",new Vector3(-.5f+(i%3)*.4f,.2f,-6+i*1.2f),new Vector3(.035f,.45f,.035f),palette[2]);}
            }
        }
    }
}
