Shader "LastLight/Drizzle" {
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
  Pass {
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct app { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
   struct v2f { float4 pos:SV_POSITION; fixed4 col:COLOR; float2 uv:TEXCOORD0; };
   v2f vert(app v) { v2f o; o.pos=UnityObjectToClipPos(v.vertex);o.col=v.color;o.uv=v.uv;return o; }
   fixed4 frag(v2f i):SV_Target {
    half2 p=abs(2.0*i.uv-1.0);half thin=saturate(1.0-p.x*p.x);
    return fixed4(i.col.rgb,i.col.a*thin*saturate(1.0-p.y*p.y));
   }
   ENDCG
  }
 }
}
