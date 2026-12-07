Shader "EngineeringLab/IKComparison"
{
    Properties { _Color ("Diagnostic color", Color) = (1, .5, .8, 1) }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex : POSITION; };
            struct Output { float4 position : SV_POSITION; };
            fixed4 _Color;
            Output vert(Input v) { Output o; o.position = UnityObjectToClipPos(v.vertex); return o; }
            fixed4 frag(Output i) : SV_Target { return _Color; }
            ENDCG
        }
    }
}
