Shader "Miren/Actor" {
Properties { [HideInInspector] _WriteDepth ("Write depth", Float) = 1 }
SubShader {
Pass {
Cull Off ZWrite [_WriteDepth] ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Foot, _Viewport;
float _Shadow;
struct Output { float4 pos:SV_POSITION; float4 color:COLOR; };
Output vert(float4 vertex:POSITION, float4 tint:COLOR) {
    // Camera at height 140, horizon y=260, focal length 850.
    float z = 140*850/max(90,_Foot.y-260);
    float unit = z/850;
    // Slight perspective scaling keeps the existing command and effect anchors stable.
    float2 local = (vertex.xy-_Foot.xy)*float2(1,-1)*unit*clamp(550/z,.95,1.05);
    float3 world = float3((_Foot.x-640)*unit, (260-_Foot.y)*unit, z);
    float sun = .48 + .08*sin(_Time.y*.57);
    float3 upright = float3(local,0);
    float3 floorOffset = float3(local.x+sun*local.y,0,-.85*local.y);
    world += lerp(upright,floorOffset,_Shadow);
    float2 screen = world.xy*850/world.z + float2(0,100);
    Output o;
    // Shared infinite projection with the stage. Bias the floor shadow forward
    // and keep the bottom pixels of boots above the receiving surface.
    float depth = max(32/world.z,32*max(60,100-screen.y)/119000.0);
    depth *= lerp(1.003,1.001,_Shadow);
    o.pos = float4(screen/float2(640,360)*_Viewport.xy*world.z,depth*world.z,world.z);
    #if !defined(UNITY_REVERSED_Z)
        o.pos.z = lerp(1,UNITY_NEAR_CLIP_VALUE,depth)*world.z;
    #endif
    float key = saturate(.45+local.y*.004-local.x*.006);
    float fill = saturate(1-abs(vertex.x-960)/380)*(.85+.15*sin(_Time.y*2));
    float3 ambient = lerp(float3(.94,.94,.97),float3(.76,.84,1),_Foot.z);
    tint.rgb *= ambient + key*float3(.18,.11,.04) + fill*float3(.02,.07,.13);
    o.color = lerp(tint,float4(.02,.035,.09,.27),_Shadow);
    return o;
}
float4 frag(Output i):SV_Target { return i.color; }
ENDCG
}
}
}
