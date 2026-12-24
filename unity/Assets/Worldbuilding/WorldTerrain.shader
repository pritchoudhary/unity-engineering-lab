Shader "EngineeringLab/WorldTerrain"
{
 SubShader {
  Tags {"RenderType"="Opaque"}
  CGPROGRAM
  #pragma surface surf Lambert vertex:vert fullforwardshadows
  struct Input {float4 color:COLOR;};
  void vert(inout appdata_full v,out Input o){UNITY_INITIALIZE_OUTPUT(Input,o);o.color=v.color;}
  void surf(Input i,inout SurfaceOutput o){o.Albedo=i.color.rgb;o.Alpha=1;}
  ENDCG
 }
 Fallback "Diffuse"
}
