Shader "TenseQuest/Tanah"
{
    Properties
    {
        _Petak ("Peta Petak (R jalan, G lantai, B teduh)", 2D) = "black" {}
        _TexDasar ("Dasar", 2D) = "white" {}
        _TexJalan ("Jalan", 2D) = "white" {}
        _TexLantai ("Lantai", 2D) = "white" {}
        _TexTebing ("Tebing", 2D) = "white" {}
        [Normal] _NrmJalan ("Normal Jalan", 2D) = "bump" {}
        [Normal] _NrmLantai ("Normal Lantai", 2D) = "bump" {}
        _Derau ("Derau", 2D) = "gray" {}
        _WarnaDasar ("Warna Dasar", Color) = (1,1,1,1)
        _WarnaDasar2 ("Warna Dasar 2", Color) = (1,1,1,1)
        _WarnaJalan ("Warna Jalan", Color) = (1,1,1,1)
        _WarnaLantai ("Warna Lantai", Color) = (1,1,1,1)
        _WarnaTebing ("Warna Tebing", Color) = (1,1,1,1)
        [HDR] _Garis ("Garis Menyala", Color) = (0,0,0,0)
        _Skala ("Skala (dasar, jalan, lantai, tebing)", Vector) = (0.25,0.3,0.3,0.25)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry-10" }
        HLSLINCLUDE
        #include "DuniaBersama.hlsl"
        TEXTURE2D(_Petak); SAMPLER(sampler_Petak);
        TEXTURE2D(_TexDasar); SAMPLER(sampler_TexDasar);
        TEXTURE2D(_TexJalan); TEXTURE2D(_TexLantai); TEXTURE2D(_TexTebing); TEXTURE2D(_NrmJalan); TEXTURE2D(_NrmLantai);
        TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
        CBUFFER_START(UnityPerMaterial)
            half4 _WarnaDasar, _WarnaDasar2, _WarnaJalan, _WarnaLantai, _WarnaTebing, _Garis; float4 _Skala;
        CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.0
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.cs.z); return o; }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.ws.xz;
                half3 d1 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.031).rgb;
                half3 d2 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.21).rgb;
                float2 geser = (d2.rb - 0.5) * 1.5 + (d1.rb - 0.5) * 0.8; // tepi jalan tidak lurus mengikuti petak
                half4 k = SAMPLE_TEXTURE2D(_Petak, sampler_Petak, (p + geser * (1 - _Garis.a) + float2(128, 96)) / float2(256, 192));
                half3 dasar = SAMPLE_TEXTURE2D(_TexDasar, sampler_TexDasar, p * _Skala.x).rgb;
                dasar = lerp(dasar, SAMPLE_TEXTURE2D(_TexDasar, sampler_TexDasar, p.yx * _Skala.x * 0.37 + 0.3).rgb, 0.45);
                dasar *= lerp(_WarnaDasar.rgb, _WarnaDasar2.rgb, smoothstep(0.3, 0.7, d1.b)) * (0.86 + 0.28 * d2.r);
                half3 jalan = SAMPLE_TEXTURE2D(_TexJalan, sampler_TexDasar, p * _Skala.y).rgb * _WarnaJalan.rgb * (0.88 + 0.24 * d1.r);
                half3 lantai = SAMPLE_TEXTURE2D(_TexLantai, sampler_TexDasar, p * _Skala.z).rgb * _WarnaLantai.rgb * (0.92 + 0.16 * d1.r);
                half wj = smoothstep(0.42, 0.58, k.r + (d2.g - 0.5) * 0.25), wl = smoothstep(0.46, 0.54, k.g);
                half tepi = saturate(1 - abs(k.r - 0.45) * 5) * (1 - wl);
                half3 alb = lerp(dasar, jalan, wj);
                alb = lerp(alb, lantai, wl);
                alb *= 1 - tepi * 0.3;
                alb *= 1 - saturate(1 - abs(k.g - 0.5) * 7) * 0.35;
                half3 nrm = half3(0, 0, 1);
                nrm = lerp(nrm, UnpackNormalScale(SAMPLE_TEXTURE2D(_NrmJalan, sampler_TexDasar, p * _Skala.y), 0.9), wj * (1 - wl));
                nrm = lerp(nrm, UnpackNormalScale(SAMPLE_TEXTURE2D(_NrmLantai, sampler_TexDasar, p * _Skala.z), 0.8), wl);
                half3 n = normalize(i.n);
                float curam = 1 - smoothstep(0.55, 0.8, n.y);
                float2 uvT = abs(n.x) > abs(n.z) ? i.ws.zy : i.ws.xy;
                half3 tebing = SAMPLE_TEXTURE2D(_TexTebing, sampler_TexDasar, uvT * _Skala.w).rgb * _WarnaTebing.rgb;
                alb = lerp(alb, tebing, curam);
                n = normalize(half3(n.x + nrm.x * (1 - curam), n.y, n.z + nrm.y * (1 - curam)));
                alb *= 1 - k.b * 0.42;
                half b0; half3 l = CahayaTQ(i.ws, n, 0.1, b0);
                half3 c = WarnaZona(alb * l, i.ws);
                // Kisi menyala untuk lantai kota Future.
                float2 g = abs(frac(p * 0.25) - 0.5);
                c += _Garis.rgb * (smoothstep(0.485, 0.497, max(g.x, g.y)) * max(wj, wl) * (0.35 + 0.65 * _TQ_Malam) * (1 - curam));
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p:POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p:POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag(float4 p:SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs:SV_POSITION; half3 n:TEXCOORD0; };
            V vert(float4 p:POSITION, float3 n:NORMAL) { V o; o.cs = TransformObjectToHClip(p.xyz); o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag(V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
