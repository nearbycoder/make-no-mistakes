// The tunnel between the real desk and the other one: scrolling text, brighter towards you.
Shader "Sam/Tokens"
{
    Properties { _MainTex("Text", 2D) = "black" {} _Tint("Near", Color) = (1,.62,.2,1) _Far("Far", Color) = (.1,.75,.7,1) _Speed("Speed", Float) = .35 _Gain("Gain", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" } Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST, _Tint, _Far; float _Speed, _Gain; CBUFFER_END
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float d : TEXCOORD1; };
            V v(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.u = i.u; o.d = distance(w, _WorldSpaceCameraPos); return o; }
            half4 f(V i) : SV_Target
            {
                float col = floor(i.u.x * 24); float sp = .5 + frac(sin(col * 91.7) * 43.3);
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.u * float2(3, 9) + float2(0, _Time.y * _Speed * sp)).r, b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.u * float2(5, 14) + float2(.37, _Time.y * _Speed * 1.9)).r;
                float k = saturate(i.d / 46); half3 c = lerp(_Tint.rgb, _Far.rgb, k) * (a * 1.7 + b * .5) * (1 - k * .5) + _Far.rgb * pow(k, 5) * 2.4;
                return half4(c * _Gain, 1);
            }
            ENDHLSL
        }
    }
}
