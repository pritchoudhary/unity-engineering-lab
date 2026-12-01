Shader "EngineeringLab/FieldSurface" {
 Properties { _Dim ("Pending dim", Float) = 1 }
 SubShader { Tags { "RenderType"="Opaque" } Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct appdata {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;};
 struct v2f {float4 vertex:SV_POSITION;float4 color:COLOR;float3 normal:TEXCOORD0;};
 v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.color=v.color;o.normal=UnityObjectToWorldNormal(v.normal);return o;}
 float _Dim;
 fixed4 frag(v2f i):SV_Target{float lighting=.55+.45*saturate(dot(normalize(i.normal),normalize(float3(-.35,.85,-.4))));return fixed4(i.color.rgb*lighting*_Dim,1);}
 ENDCG
 } }
}
