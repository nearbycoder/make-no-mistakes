// A sheet of fire: rising noise, eaten away from the top, hotter in the middle.
Shader "Sam/Flame"
{
    Properties { _Gain("Gain", Float) = 2.4 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) float _Gain; CBUFFER_END
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float s : TEXCOORD1; };
            V v(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.u = i.u; float3 w = TransformObjectToWorld(0); o.s = frac(dot(w, float3(3.17, 5.3, 7.7))) * 40; return o; }
            float h(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }
            float n(float2 p) { float2 i = floor(p), k = frac(p); k = k * k * (3 - 2 * k); return lerp(lerp(h(i), h(i + float2(1, 0)), k.x), lerp(h(i + float2(0, 1)), h(i + 1), k.x), k.y); }
            float fbm(float2 p) { float a = 0, w = .5; for (int i = 0; i < 4; i++) { a += n(p) * w; p = p * 2.1 + 7.3; w *= .5; } return a; }
            half4 f(V i) : SV_Target
            {
                float t = _Time.y * 1.15 + i.s; float2 u = i.u; float2 q = float2((u.x - .5) * 2, u.y);
                float2 w = float2(fbm(float2(q.x * 2.2 + i.s, q.y * 2 - t * 1.5)), fbm(float2(q.x * 2.2 - i.s, q.y * 2 - t * 1.9 + 5))) - .5; q.x += w.x * .9 * q.y; q.y += w.y * .25;
                float tongue = fbm(float2(q.x * 3.6 + i.s * 2, q.y * 1.35 - t * 1.7)), fine = fbm(float2(q.x * 9 + i.s, q.y * 4.2 - t * 3.6));
                float edge = 1 - smoothstep(.25, 1, abs(q.x)); float d = tongue * 1.25 + fine * .45 - .25 - pow(saturate(q.y), .75) * 1.12; d *= edge; d *= smoothstep(0, .16, u.y + (fine - .5) * .12);
                float k = saturate(d * 2.1); half3 c = lerp(half3(.55, .045, .004), half3(1, .26, .025), smoothstep(.02, .3, k)); c = lerp(c, half3(1, .62, .2), smoothstep(.3, .7, k)); c = lerp(c, half3(1, .88, .6), smoothstep(.75, 1, k));
                float al = smoothstep(.0, .38, k); return half4(c * al * _Gain * (.35 + k * .9), al * .45);
            }
            ENDHLSL
        }
    }
}
