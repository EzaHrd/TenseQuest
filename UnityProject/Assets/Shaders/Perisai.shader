Shader "TenseQuest/Perisai"
{
    // Energi waktu: kubah zona rusak, hologram, jembatan cahaya, dan gerbang lomba.
    Properties
    {
        [HDR] _Warna ("Warna", Color) = (0.4,1.2,1.6,1)
        _Isi ("Isi", Range(0,1)) = 0.12
        _Tepi ("Pangkat Tepi", Range(0.3,8)) = 2.5
        _Garis ("Garis Pindai", Float) = 3
        _Derau ("Derau", 2D) = "gray" {}
        _Glitch ("Glitch", Range(0,1)) = 0.3
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" }
        Blend SrcAlpha One ZWrite Off Cull [_Cull]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            CBUFFER_START(UnityPerMaterial) half4 _Warna; half _Isi, _Tepi, _Garis, _Glitch, _Cull; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(i.p.xyz);
                float g = step(0.93, frac(sin(floor(o.ws.y * 4) * 12.9 + floor(_TQ_Angin.w * 9) * 7.7) * 43758.5));
                o.ws.x += g * _Glitch * 0.35; o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 v = GetWorldSpaceNormalizeViewDir(i.ws);
                half f = pow(1 - abs(dot(normalize(i.n), v)), _Tepi);
                half g = 0.65 + 0.35 * sin(i.ws.y * _Garis * 6.28 - _TQ_Angin.w * 5);
                half d = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, i.ws.xy * 0.11 + i.ws.zz * 0.07 + _TQ_Angin.w * 0.03).b;
                half pecah = smoothstep(0.55, 0.62, d) * _Glitch;
                return half4(_Warna.rgb, saturate((_Isi + f + pecah * 0.5) * g * _Warna.a));
            }
            ENDHLSL
        }
    }
}
