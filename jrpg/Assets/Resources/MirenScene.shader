Shader "Miren/Scene" {
Properties { _MainTex ("Painting", 2D) = "white" {} }
SubShader {
Pass {
Cull Off ZWrite On ZTest Always
CGPROGRAM
#pragma target 3.0
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
float _Night, _Water;
struct Stage { float4 pos:SV_POSITION; float3 projected:TEXCOORD0; };
Stage vert(appdata_img v) {
    Stage o;
    // The camera is 140 units above the floor. The far wall meets it at z=1983.
    float z = 119000.0/max(60.0,460.0-720.0*v.texcoord.y);
    float4 clip = UnityObjectToClipPos(v.vertex);
    o.pos = float4(clip.xy*z,32,z);
    #if !defined(UNITY_REVERSED_Z)
        o.pos.z = lerp(z,UNITY_NEAR_CLIP_VALUE*z,32/z);
    #endif
    // Preserve the existing painting as a camera-projected texture.
    o.projected = float3(v.texcoord.xy*z,z);
    return o;
}
float3 sampleLevel(float2 uv, float level) {
    return tex2Dlod(_MainTex,float4(uv,0,level)).rgb;
}
float4 frag(Stage i):SV_Target {
    float t = _Time.y;
    float2 grid = float2(1280,720);
    float2 uv = (floor(i.projected.xy/i.projected.z*grid)+.5)/grid;
    float nearWeight = saturate(260/i.projected.z);
    float depth = lerp(smoothstep(.16,.84,uv.y),1-nearWeight,.32);
    uv = .007 + uv*.986;
    uv.x += sin(t*.23)*lerp(.004,.0006,depth);
    float focus = abs(uv.y-.42+.075*(uv.x-.5));
    float blur = max(smoothstep(.14,.53,focus),.42*smoothstep(.16,.48,abs(nearWeight-.47)));
    float3 base = sampleLevel(uv,blur*2.3);
    float3 soft = sampleLevel(uv,4);
    float3 color = base + max(soft-.62,0)*.28;
    float2 ray = (uv-float2(.27,.78))*float2(1.78,1);
    float halo = 1/(1+45*dot(ray,ray));
    float3 warm = lerp(float3(1,.72,.38),float3(.51,.68,1),_Night);
    color += warm*halo*(.09+.012*sin(t*.57));
    color += warm*.032*exp(-160*abs(length(ray)-.19))*halo;
    float2 lamp = uv-float2(.75,.39);
    color += float3(.02,.05,.08)*(.85+.15*sin(t*2))/(1+68*dot(lamp,lamp));
    float mist = depth*(.075+.024*sin(t*.35+uv.x*12+uv.y*17));
    color = lerp(color,lerp(float3(.78,.81,.89),float3(.31,.42,.65),_Night),mist);
    if (_Water>.5 && abs(uv.y-.458)<.053) {
        float band = saturate(1-abs(uv.y-.458)*19)*saturate((base.b-base.r)*6);
        float wave = sin(uv.y*380+t*2+uv.x*15);
        float3 reflected = sampleLevel(float2(uv.x+.004*wave,1.02-uv.y),2);
        color = lerp(color,reflected,band*(.065+.035*wave));
    }
    float2 edge = uv-.5;
    return float4(color*(1-.39*dot(edge,edge)),1);
}
ENDCG
}
}
}
