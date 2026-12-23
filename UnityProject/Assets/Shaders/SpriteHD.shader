Shader "TenseQuest/SpriteHD"
{
    // Turunan HD2DSpriteLit buatan Julfikar: ditambah kilat saat terkena serangan, larut waktu, dan warna zona rusak.
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _BaseColor ("Warna", Color) = (1,1,1,1)
        _Cutoff ("Batas Alfa", Range(0.05,0.9)) = 0.35
        _Kilat ("Kilat", Range(0,1)) = 0
        _WarnaKilat ("Warna Kilat", Color) = (1,1,1,1)
        _Larut ("Larut", Range(0,1)) = 0
        [HDR] _TepiLarut ("Tepi Larut", Color) = (0.4,1.8,2.4,1)
        _Pijar ("Pijar Sendiri", Range(0,2)) = 0
        _Derau ("Derau", 2D) = "gray" {}
        _Kostum ("Kostum", Vector) = (0,0,0,0)
        _KebalZona ("Kebal Warna Zona", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #include "DuniaBersama.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor, _WarnaKilat, _TepiLarut, _Kostum; half _Cutoff, _Kilat, _Larut, _Pijar, _KebalZona;
        CBUFFER_END
        struct A { float4 p:POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; };
        float3 Balik(float3 p)
        {
            float2 f = (abs(unity_SpriteProps.x) > 0.001 && abs(unity_SpriteProps.y) > 0.001) ? unity_SpriteProps.xy : float2(1, 1);
            return float3(p.xy * f, p.z);
        }
        half4 WarnaSprite(half4 v)
        {
            half4 s = (unity_SpriteColor.a > 0.001 || dot(unity_SpriteColor.rgb, unity_SpriteColor.rgb) > 0.0001) ? half4(unity_SpriteColor) : half4(1, 1, 1, 1);
            return v * _BaseColor * s;
        }
        half Potong(float2 uv, half alfa, float4 cs)
        {
            half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).a;
            clip(a - _Cutoff);
            clip(alfa - DitherTQ(cs.xy) * step(alfa, 0.98)); // sprite setengah tembus memakai titik-titik halus
            half d = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, uv * 1.3).r;
            clip(d - _Larut * 1.05 + 0.001);
            return smoothstep(0.09, 0.0, d - _Larut * 1.05) * step(0.001, _Larut);
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; float3 ws:TEXCOORD1; half3 n:TEXCOORD2; half fog:TEXCOORD3; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(Balik(i.p.xyz)); o.cs = TransformWorldToHClip(o.ws); o.uv = i.uv; o.c = WarnaSprite(i.c);
                o.n = normalize(half3(0, 1, -0.75)); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag(V i) : SV_Target
            {
                half tepi = Potong(i.uv, i.c.a, i.cs);
                half3 alb = SAMPLE_TEXTURE2D_BIAS(_MainTex, sampler_MainTex, i.uv, -0.5).rgb;
                alb = GantiKostum(alb, _Kostum) * i.c.rgb;
                // Bayangan dibaca sedikit di depan badan, supaya tokoh tidak menggelapi dirinya sendiri.
                half b0; half3 l = CahayaTQ(i.ws + float3(0, 0.1, -0.35), i.n, 0.5, b0);
                l = max(l, 0.16);
                half3 c = alb * lerp(l, 1, saturate(_Pijar)) * (1 + max(0, _Pijar - 1));
                c = lerp(WarnaZona(c, i.ws), c, _KebalZona);
                c = lerp(c, _WarnaKilat.rgb * 1.6, _Kilat);
                c += _TepiLarut.rgb * tepi;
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
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half a:TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(Balik(i.p.xyz)) - float3(0, 0, -0.02);
                o.cs = ApplyShadowClamping(TransformWorldToHClip(ws)); o.uv = i.uv; o.a = WarnaSprite(i.c).a; return o;
            }
            half4 frag(V i) : SV_Target { Potong(i.uv, i.a, i.cs); return 0; }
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
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half a:TEXCOORD1; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(Balik(i.p.xyz)); o.uv = i.uv; o.a = WarnaSprite(i.c).a; return o; }
            half4 frag(V i) : SV_Target { Potong(i.uv, i.a, i.cs); return i.cs.z; }
            ENDHLSL
        }
    }
}
