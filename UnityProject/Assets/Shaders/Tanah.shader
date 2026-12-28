Shader "TenseQuest/Tanah"
{
    Properties
    {
        _Petak ("Peta Petak (R jalan, G lantai, B teduh)", 2D) = "black" {}
        _TexDasar ("Dasar", 2D) = "white" {}
        _TexJalan ("Jalan", 2D) = "white" {}
        _TexLantai ("Lantai", 2D) = "white" {}
        _TexTebing ("Tebing", 2D) = "white" {}
        [Normal] _NrmDasar ("Normal Dasar", 2D) = "bump" {}
        [Normal] _NrmJalan ("Normal Jalan", 2D) = "bump" {}
        [Normal] _NrmLantai ("Normal Lantai", 2D) = "bump" {}
        _SftDasar ("Sifat Dasar (R kasar, G teduh celah, B tinggi)", 2D) = "white" {}
        _SftJalan ("Sifat Jalan", 2D) = "white" {}
        _SftLantai ("Sifat Lantai", 2D) = "white" {}
        _Kasar ("Kasar (dasar, jalan, lantai, tebing)", Vector) = (1,1,1,1)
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
        TEXTURE2D(_NrmDasar); TEXTURE2D(_SftDasar); TEXTURE2D(_SftJalan); TEXTURE2D(_SftLantai);
        TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
        CBUFFER_START(UnityPerMaterial)
            half4 _WarnaDasar, _WarnaDasar2, _WarnaJalan, _WarnaLantai, _WarnaTebing, _Garis; float4 _Skala; half4 _Kasar;
        CBUFFER_END

        // Foto bahan dinetralkan di sekitar kelabu tengah, jadi dikali dua lalu diwarnai palet dunia.
        #define FOTO(t, u, d) (SAMPLE_TEXTURE2D_GRAD(t, sampler_TexDasar, u, dx * (d), dy * (d)).rgb * 2)
        #define SIFAT(t, u, d) SAMPLE_TEXTURE2D_GRAD(t, sampler_LinearRepeat, u, dx * (d), dy * (d)).rgb
        #define ARAH(t, u, d, k) UnpackNormalScale(SAMPLE_TEXTURE2D_GRAD(t, sampler_TexDasar, u, dx * (d), dy * (d)), k)

        struct Petak { half jalan, lantai, tepi, garisLantai, teduh; half3 d1, d2, sj, sl; };
        // Bobot tiap lapisan. Tepi jalan mengikuti tinggi batunya, jadi rumput masuk ke celah dan bukan memudar rata.
        Petak BacaPetak(float2 p, float2 dx, float2 dy)
        {
            Petak o;
            o.d1 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.031).rgb;
            o.d2 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.21).rgb;
            float2 geser = (o.d2.rb - 0.5) * 1.5 + (o.d1.rb - 0.5) * 0.8; // tepi jalan tidak lurus mengikuti petak
            half4 k = SAMPLE_TEXTURE2D(_Petak, sampler_Petak, (p + geser * (1 - _Garis.a) + float2(128, 96)) / float2(256, 192));
            o.sj = half3(1, 1, 0.5); o.sl = o.sj;
            half j = k.r + (o.d2.g - 0.5) * 0.25;
            if (j > 0.25) { o.sj = SIFAT(_SftJalan, p * _Skala.y, _Skala.y); j += (o.sj.b - 0.5) * 0.34 * (1 - _Garis.a); }
            if (k.g > 0.4) o.sl = SIFAT(_SftLantai, p * _Skala.z, _Skala.z);
            o.jalan = smoothstep(0.42, 0.58, j); o.lantai = smoothstep(0.46, 0.54, k.g);
            o.tepi = saturate(1 - abs(k.r - 0.45) * 5) * (1 - o.lantai);
            o.garisLantai = saturate(1 - abs(k.g - 0.5) * 7);
            o.teduh = k.b;
            return o;
        }
        half KasarTQ(Petak k, half kasarDasar) { return saturate(lerp(lerp(kasarDasar, k.sj.r * _Kasar.y, k.jalan), k.sl.r * _Kasar.z, k.lantai)); }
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
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fog
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.cs.z); return o; }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.ws.xz, dx = ddx(p), dy = ddy(p);
                half3 ng = normalize(i.n);
                float curam = 1 - smoothstep(0.55, 0.8, ng.y);
                Petak k = BacaPetak(p, dx, dy);
                half wj = k.jalan, wl = k.lantai;
                half3 alb = 0, nrm = half3(0, 0, 1), sifat = half3(1, 1, 0.5);
                if (wj * (1 - wl) + wl < 0.995)
                {
                    float s2 = _Skala.x * 0.37;
                    alb = lerp(FOTO(_TexDasar, p * _Skala.x, _Skala.x), SAMPLE_TEXTURE2D_GRAD(_TexDasar, sampler_TexDasar, p.yx * s2 + 0.3, dx.yx * s2, dy.yx * s2).rgb * 2, 0.4);
                    alb *= lerp(_WarnaDasar.rgb, _WarnaDasar2.rgb, smoothstep(0.3, 0.7, k.d1.b)) * (0.86 + 0.28 * k.d2.r);
                    nrm = ARAH(_NrmDasar, p * _Skala.x, _Skala.x, 0.8);
                    sifat = SIFAT(_SftDasar, p * _Skala.x, _Skala.x);
                }
                half kasar = KasarTQ(k, saturate(sifat.r * _Kasar.x)), ao = lerp(lerp(sifat.g, k.sj.g, wj), k.sl.g, wl), tinggi = lerp(lerp(sifat.b, k.sj.b, wj), k.sl.b, wl);
                if (wj * (1 - wl) > 0.005)
                {
                    alb = lerp(alb, FOTO(_TexJalan, p * _Skala.y, _Skala.y) * _WarnaJalan.rgb * (0.88 + 0.24 * k.d1.r), wj);
                    nrm = lerp(nrm, ARAH(_NrmJalan, p * _Skala.y, _Skala.y, 1.0), wj);
                }
                if (wl > 0.005)
                {
                    alb = lerp(alb, FOTO(_TexLantai, p * _Skala.z, _Skala.z) * _WarnaLantai.rgb * (0.92 + 0.16 * k.d1.r), wl);
                    nrm = lerp(nrm, ARAH(_NrmLantai, p * _Skala.z, _Skala.z, 0.9), wl);
                }
                alb *= (1 - k.tepi * 0.3) * (1 - k.garisLantai * 0.35);
                if (curam > 0.005)
                {
                    float2 uvT = (abs(ng.x) > abs(ng.z) ? i.ws.zy : i.ws.xy) * _Skala.w;
                    alb = lerp(alb, SAMPLE_TEXTURE2D(_TexTebing, sampler_TexDasar, uvT).rgb * 2 * _WarnaTebing.rgb, curam);
                    kasar = lerp(kasar, 0.9, curam); ao = lerp(ao, 1, curam);
                }
                alb *= 1 - k.teduh * 0.42;
                half basah = 0, g = GenangTQ(i.ws, ng.y, tinggi, basah) * max(wj, wl);
                basah *= max(wj, wl);
                BidangTQ b;
                b.alb = alb * lerp(1, 0.62, max(g, basah * 0.8));
                b.n = normalize(half3(ng.x + nrm.x * (1 - curam) * (1 - g), ng.y, ng.z + nrm.y * (1 - curam) * (1 - g)));
                b.kasar = lerp(kasar * lerp(1, 0.6, basah), 0.04, g); b.ao = lerp(ao, 1, g);
                b.logam = 0; b.pantul = g * 0.3; b.bungkus = 0.1; b.tembus = 0;
                half b0; half3 c = SinarTQ(i.cs, i.ws, GetWorldSpaceNormalizeViewDir(i.ws), b, b0);
                c = WarnaZona(c, i.ws);
                // Kisi menyala untuk lantai kota Future.
                float2 q = abs(frac(p * 0.25) - 0.5);
                c += _Garis.rgb * (smoothstep(0.485, 0.497, max(q.x, q.y)) * max(wj, wl) * (0.35 + 0.65 * _TQ_Malam) * (1 - curam));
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
            struct V { float4 cs:SV_POSITION; half3 n:TEXCOORD0; float3 ws:TEXCOORD1; };
            V vert(float4 p:POSITION, float3 n:NORMAL) { V o; o.ws = TransformObjectToWorld(p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.ws.xz, dx = ddx(p), dy = ddy(p);
                half3 n = normalize(i.n);
                Petak k = BacaPetak(p, dx, dy);
                half w = max(k.jalan, k.lantai), basah, g = GenangTQ(i.ws, n.y, lerp(k.sj.b, k.sl.b, k.lantai), basah) * w;
                half kasar = lerp(KasarTQ(k, 1) * lerp(1, 0.6, basah * w), 0.04, g);
                return half4(n, kasar < 0.62 ? 1 - kasar : 0);
            }
            ENDHLSL
        }
    }
}
