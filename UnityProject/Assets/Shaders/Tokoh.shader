Shader "TenseQuest/Tokoh"
{
    // Tokoh 3D bergaya anime: bayangan dua nada, garis tepi tipis, kilau rambut dan logam, serta wajah dengan ekspresi.
    // Warna titik = warna dasar (alfa = kain kostum), uv0 = letak wajah, uv1 = (kelas bahan, posisi sepanjang helai), uv2 = lapis dalam (kaki).
    Properties
    {
        _Wajah ("Wajah", 2D) = "black" {}
        _SelMata ("Ekspresi Mata", Float) = 0
        _SelMulut ("Bentuk Mulut", Float) = 0
        _Garis ("Tebal Garis", Range(0,4)) = 1.35
        _Kilat ("Kilat", Range(0,1)) = 0
        _WarnaKilat ("Warna Kilat", Color) = (1,1,1,1)
        _Larut ("Larut", Range(0,1)) = 0
        [HDR] _TepiLarut ("Tepi Larut", Color) = (0.4,1.8,2.4,1)
        _Kostum ("Kostum", Vector) = (0,0,0,0)
        _Tembus ("Tembus", Range(0,1)) = 1
        _Rona ("Rona", Color) = (1,1,1,1)
        [HDR] _Pijar ("Pijar", Color) = (0,0,0,1)
        _KebalZona ("Kebal Warna Zona", Range(0,1)) = 1
        _Derau ("Derau", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10" }
        HLSLINCLUDE
        #include "DuniaBersama.hlsl"
        TEXTURE2D(_Wajah); SAMPLER(sampler_Wajah); TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
        CBUFFER_START(UnityPerMaterial)
            half4 _WarnaKilat, _TepiLarut, _Kostum, _Rona, _Pijar; half _SelMata, _SelMulut, _Garis, _Kilat, _Larut, _Tembus, _KebalZona;
        CBUFFER_END
        struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; float2 uv:TEXCOORD0; float2 k:TEXCOORD1; float dalam:TEXCOORD2; };

        // Kaki berada di lapis dalam: kedalamannya digeser menjauh sedikit supaya tidak pernah menembus rok dan jubah di depannya.
        float4 KlipLapis(float3 ws, float dalam)
        {
            float4 cs = TransformWorldToHClip(ws);
            if (dalam > 0.001)
            {
                float4 c2 = TransformWorldToHClip(ws + normalize(ws - _WorldSpaceCameraPos) * (dalam * 0.075));
                cs.z = c2.z / c2.w * cs.w;
            }
            return cs;
        }

        half Larutkan(float3 os, float4 cs)
        {
            float jauh = LinearEyeDepth(cs.z, _ZBufferParams);
            clip(_Tembus * smoothstep(0.55, 1.15, jauh) - DitherTQ(cs.xy) * step(_Tembus * smoothstep(0.55, 1.15, jauh), 0.98));
            if (_Larut < 0.001) return 0;
            half d = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, os.xy * 0.9 + os.z).r;
            clip(d - _Larut * 1.05 + 0.001);
            return smoothstep(0.09, 0.0, d - _Larut * 1.05);
        }
        half4 Dasar(half4 c)
        {
            half3 l = SRGBToLinear(c.rgb);
            return half4(l, c.a);
        }
        half3 Kostum(half3 lin, half a)
        {
            if (_Kostum.w < 0.5 || a < 0.5) return lin;
            return lerp(lin, SRGBToLinear(GantiKostum(LinearToSRGB(lin), _Kostum)), a);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half4 c:COLOR; float2 uv:TEXCOORD2; float2 k:TEXCOORD3; float3 os:TEXCOORD4; half fog:TEXCOORD5; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = KlipLapis(o.ws, i.dalam); o.n = TransformObjectToWorldNormal(i.n);
                o.c = Dasar(i.c); o.uv = i.uv; o.k = i.k; o.os = i.p.xyz; o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 Sel(float2 uv, float4 kotak, float2 asal, float2 besar)
            {
                float2 q = float2((uv.x - kotak.x) / (kotak.y - kotak.x), (uv.y - kotak.z) / (kotak.w - kotak.z));
                half dalam = all(q > 0.004) && all(q < 0.996);
                float2 dx = ddx(uv) / float2(kotak.y - kotak.x, kotak.w - kotak.z) * besar, dy = ddy(uv) / float2(kotak.y - kotak.x, kotak.w - kotak.z) * besar;
                half4 t = SAMPLE_TEXTURE2D_GRAD(_Wajah, sampler_Wajah, asal + saturate(q) * besar, dx * 0.6, dy * 0.6);
                t.a *= dalam;
                return t;
            }
            half4 frag(V i) : SV_Target
            {
                half tepi = Larutkan(i.os, i.cs);
                half3 alb = Kostum(i.c.rgb, i.c.a) * _Rona.rgb;
                half kulit = step(0.2, i.k.x) * step(i.k.x, 0.4), rambut = step(0.4, i.k.x) * step(i.k.x, 0.6), logam = step(0.6, i.k.x) * step(i.k.x, 0.8), nyala = step(0.8, i.k.x);
                half mata = 0;
                if (kulit > 0.5 && i.k.y > 0.5)
                {
                    float kol = fmod(_SelMata, 2.0), bar = floor(_SelMata / 2.0);
                    half4 m = Sel(i.uv, float4(0.17, 0.83, 0.28, 0.64), float2(kol * 0.5, 0.75 - bar * 0.25), float2(0.5, 0.25));
                    half4 b = Sel(i.uv, float4(0.33, 0.67, 0.10, 0.28), float2(fmod(_SelMulut, 4.0) * 0.25, 0.125 - floor(_SelMulut / 4.0) * 0.125), float2(0.25, 0.125));
                    // Rona pipi dan ujung hidung.
                    float2 pp = float2(abs(i.uv.x - 0.5) - 0.20, i.uv.y - 0.255);
                    alb = lerp(alb, alb * half3(1.0, 0.62, 0.58), exp(-dot(pp * float2(11, 19), pp * float2(11, 19))) * 0.42);
                    float2 hd = float2(i.uv.x - 0.5, i.uv.y - 0.272);
                    alb = lerp(alb, alb * half3(0.86, 0.52, 0.48), exp(-dot(hd * float2(42, 85), hd * float2(42, 85))) * 0.55);
                    alb = lerp(alb, m.rgb, m.a);
                    alb = lerp(alb, b.rgb, b.a);
                    mata = max(m.a, b.a);
                }

                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.ws));
                // Bayangan dibaca sedikit ke arah matahari, supaya rambut dan kerah tidak mengotori wajah.
                Light m1 = GetMainLight(TransformWorldToShadowCoord(i.ws + n * 0.03 + _MainLightPosition.xyz * 0.12));
                half ndl = dot(n, m1.direction);
                half bay = lerp(1, m1.shadowAttenuation, kulit > 0.5 && i.k.y > 0.5 ? 0.35 : 0.8);
                half terang = smoothstep(-0.02, 0.10, ndl * 0.5 + 0.5 - 0.44) * smoothstep(0.25, 0.65, bay);
                half3 redup = lerp(half3(0.60, 0.58, 0.80), half3(0.92, 0.62, 0.60), kulit);
                half3 sekitar = AmbienTQ(half3(0, 0.6, 0));
                half3 cahaya = (sekitar * 0.75 + m1.color * 0.30) * redup;
                cahaya = lerp(cahaya, sekitar * 0.55 + m1.color * 0.78, terang);
                cahaya = lerp(cahaya, max(cahaya, sekitar * 0.55 + m1.color * 0.55), mata * 0.7);
                #ifdef _ADDITIONAL_LIGHTS
                uint jml = GetAdditionalLightsCount();
                for (uint a = 0u; a < jml; ++a)
                {
                    Light l = GetAdditionalLight(a, i.ws);
                    cahaya += l.color * min(1.2, l.distanceAttenuation) * smoothstep(0.0, 0.35, dot(n, l.direction) * 0.5 + 0.35) * 0.6;
                }
                #endif
                cahaya = max(cahaya, 0.13);
                half3 c = alb * cahaya;

                float3 h = normalize(m1.direction + v);
                if (rambut > 0.5)
                {
                    float3 t = normalize(float3(0, 1, 0) - n * n.y);
                    float th = dot(t, normalize(h + float3(0, 0.25, 0))) + (frac(i.k.y * 7.0) - 0.5) * 0.03;
                    half k = smoothstep(0.955, 0.985, sqrt(saturate(1 - th * th))) * smoothstep(0.05, 0.5, dot(n, v));
                    c += (alb * 0.9 + 0.05) * k * (0.25 + 0.55 * terang) * (m1.color * 0.7 + sekitar * 0.4);
                }
                if (logam > 0.5)
                {
                    float3 r = reflect(-v, n);
                    half g = smoothstep(-0.15, 0.55, r.y) * 0.85 + smoothstep(0.05, -0.55, r.y) * 0.28;
                    c = alb * cahaya * (0.50 + g) + alb * smoothstep(0.90, 0.95, dot(n, h)) * m1.color * 0.9;
                }
                half sisi = pow(1 - saturate(dot(n, v)), 4);
                c += (alb * 0.65 + 0.10) * smoothstep(0.28, 0.62, sisi) * (m1.color * (0.35 + 0.5 * terang) + sekitar * 0.35) * (1 - mata) * 0.55;
                // Matahari di belakang tokoh menembus tepi rambut dan kain.
                half belakang = pow(saturate(-dot(v, m1.direction)), 3) * smoothstep(0.12, 0.55, sisi) * max(rambut, i.c.a);
                c += (alb * 1.3 + 0.06) * m1.color * (belakang * bay * (1 - mata));
                c = lerp(c, alb * 2.2, nyala);
                c = lerp(WarnaZona(c, i.ws), c, _KebalZona);
                c += _Pijar.rgb * (0.35 + sisi);
                c = lerp(c, _WarnaKilat.rgb * 1.6, _Kilat);
                c += _TepiLarut.rgb * tepi;
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Garis"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            struct V { float4 cs:SV_POSITION; half4 c:COLOR; float3 os:TEXCOORD0; half fog:TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.p.xyz), n = TransformObjectToWorldNormal(i.n);
                float jauh = distance(ws, _WorldSpaceCameraPos);
                half muka = step(0.2, i.k.x) * step(i.k.x, 0.4) * step(0.5, i.k.y);
                ws += n * (_Garis * 0.001 * clamp(jauh * 0.30, 0.6, 5.0)) * (muka > 0.5 ? 0.55 : 1.0);
                o.cs = KlipLapis(ws, i.dalam); o.os = i.p.xyz; o.fog = ComputeFogFactor(o.cs.z);
                half3 b = Kostum(SRGBToLinear(i.c.rgb), i.c.a) * _Rona.rgb;
                o.c = half4(b * b * 0.35 + b * half3(0.13, 0.09, 0.11), 1); return o;
            }
            half4 frag(V i) : SV_Target
            {
                Larutkan(i.os, i.cs);
                half3 c = i.c.rgb * (AmbienTQ(half3(0, 1, 0)) + _MainLightColor.rgb * 0.5);
                c = lerp(c, _WarnaKilat.rgb * 1.6, _Kilat) + _Pijar.rgb * 0.5;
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
            struct V { float4 cs:SV_POSITION; float3 os:TEXCOORD0; };
            float3 _LightDirection;
            V vert(A i)
            {
                V o; o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.p.xyz), TransformObjectToWorldNormal(i.n), _LightDirection))); o.os = i.p.xyz; return o;
            }
            half4 frag(V i) : SV_Target
            {
                clip(_Tembus - DitherTQ(i.cs.xy) * step(_Tembus, 0.98));
                if (_Larut > 0.001) clip(SAMPLE_TEXTURE2D(_Derau, sampler_Derau, i.os.xy * 0.9 + i.os.z).r - _Larut * 1.05);
                return 0;
            }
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
            struct V { float4 cs:SV_POSITION; float3 os:TEXCOORD0; };
            V vert(A i) { V o; o.cs = KlipLapis(TransformObjectToWorld(i.p.xyz), i.dalam); o.os = i.p.xyz; return o; }
            half4 frag(V i) : SV_Target { Larutkan(i.os, i.cs); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs:SV_POSITION; float3 os:TEXCOORD0; half3 n:TEXCOORD1; };
            V vert(A i) { V o; o.cs = KlipLapis(TransformObjectToWorld(i.p.xyz), i.dalam); o.os = i.p.xyz; o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { Larutkan(i.os, i.cs); return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
        Pass
        {
            // Gerak tiap titik antarbingkai, supaya blur gerak tidak mengaburkan tokoh yang dikejar kamera.
            Name "MotionVectors"
            Tags { "LightMode"="MotionVectors" }
            ColorMask RG
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MotionVectorsCommon.hlsl"
            struct B { float4 p:POSITION; float dalam:TEXCOORD2; float3 lama:TEXCOORD4; };
            struct V { float4 cs:SV_POSITION; float3 os:TEXCOORD0; float4 kini:TEXCOORD1; float4 dulu:TEXCOORD2; };
            V vert(B i)
            {
                V o; float3 ws = TransformObjectToWorld(i.p.xyz); o.cs = KlipLapis(ws, i.dalam); o.os = i.p.xyz;
                o.kini = mul(_NonJitteredViewProjMatrix, float4(ws, 1));
                o.dulu = mul(_PrevViewProjMatrix, mul(UNITY_PREV_MATRIX_M, unity_MotionVectorsParams.x == 1 ? float4(i.lama, 1) : i.p));
                return o;
            }
            float4 frag(V i) : SV_Target { Larutkan(i.os, i.cs); return float4(CalcNdcMotionVectorFromCsPositions(i.kini, i.dulu), 0, 0); }
            ENDHLSL
        }
    }
}
