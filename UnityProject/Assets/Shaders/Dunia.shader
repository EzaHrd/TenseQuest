Shader "TenseQuest/Dunia"
{
    Properties
    {
        _BaseMap ("Tekstur", 2D) = "white" {}
        _BaseColor ("Warna", Color) = (1,1,1,1)
        [Normal] _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Kuat Normal", Range(0,2)) = 1
        _SifatMap ("Sifat (R kasar, G teduh celah, B tinggi)", 2D) = "white" {}
        _Kasar ("Kasar", Range(0,2)) = 0.85
        _Logam ("Logam", Range(0,1)) = 0
        _TembusCahaya ("Tembus Cahaya", Range(0,1)) = 0
        _WarnaTitik ("Pakai Warna Titik", Range(0,1)) = 1
        _Genang ("Bisa Tergenang", Range(0,1)) = 0
        _Cutoff ("Batas Alfa", Range(0,1)) = 0.4
        [HDR] _Emisi ("Emisi", Color) = (0,0,0,0)
        _EmisiMap ("Peta Emisi", 2D) = "white" {}
        _EmisiMalam ("Menyala Hanya Malam", Range(0,1)) = 0
        _Goyang ("Goyang Angin", Range(0,1)) = 0
        _Tembus ("Lubang Pandang", Range(0,1)) = 1
        _Salju ("Lumut Atas", Color) = (0.4,0.55,0.25,0)
        _Rona ("Rona (alfa = titik tembus)", Color) = (1,1,1,1)
        _Pudar ("Pudarkan Warna Tekstur", Range(0,1)) = 0
        _Detail ("Tekstur Netral (kelabu tengah = tetap)", Range(0,1)) = 0
        _EmisiWarna ("Emisi Memakai Warna Titik", Range(0,1)) = 0
        _Pantul ("Pantulan Tambahan", Range(0,1)) = 0
        [Toggle(_CUTOUT)] _PakaiAlfa ("Pakai Alfa", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull [_Cull]
        HLSLINCLUDE
        #include "DuniaBersama.hlsl"
        #pragma shader_feature_local _CUTOUT
        #pragma multi_compile_instancing
        #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
        #ifdef LOD_FADE_CROSSFADE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
        #endif
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_EmisiMap); SAMPLER(sampler_EmisiMap);
        TEXTURE2D(_SifatMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half _BumpScale; half _Cutoff; half4 _Emisi; half _EmisiMalam;
            half _Goyang; half _Kasar; half _Tembus; half4 _Salju; half4 _Rona; half _Pudar; half _PakaiAlfa; half _Cull; half _Detail; half _EmisiWarna; half _Pantul; half _Logam; half _TembusCahaya; half _Genang; half _WarnaTitik;
        CBUFFER_END
        struct A { float4 p:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; half4 c:COLOR; float4 b:TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
        // b (UV1) hanya diisi mesh .benda: x = kelenturan titik itu dalam 0,255 m, z = 1 sebagai penanda
        // (mesh tanpa UV1 menerima UV0 dengan z = 0, jadi penandanya tidak boleh di x atau y).
        // Pada mesh itu warna titik tersimpan sebagai sRGB dan alfanya adalah teduh celah (AO).
        float3 PosisiTQ(float4 p, float4 b)
        {
            float3 ws = TransformObjectToWorld(p.xyz);
            if (b.z > 0.5) return b.x > 0.001 ? Goyang(ws, 0.75, b.x) : ws;
            if (_Goyang > 0.001)
            {
                float y = max(0, ws.y - TransformObjectToWorld(float3(0,0,0)).y);
                ws = Goyang(ws, _Goyang, min(y, 6.0) * 0.12 + 0.02 * y);
            }
            return ws;
        }
        void Potong(float2 uv, float4 cs, float wsY, bool lubang)
        {
            #ifdef _CUTOUT
            clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a * _BaseColor.a - _Cutoff);
            #endif
            #ifdef LOD_FADE_CROSSFADE
            LODFadeCrossFade(cs);
            #endif
            if (_Rona.a < 0.98) clip(_Rona.a - DitherTQ(cs.xy));
            if (lubang) LubangPandang(cs, wsY, _Tembus);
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
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fog
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; float3 ws:TEXCOORD1; half3 n:TEXCOORD2; half4 t:TEXCOORD3; half2 fog:TEXCOORD4; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            V vert(A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o);
                o.ws = PosisiTQ(i.p, i.b); o.cs = TransformWorldToHClip(o.ws); o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.n = TransformObjectToWorldNormal(i.n); o.t = half4(TransformObjectToWorldDir(i.t.xyz), i.t.w * GetOddNegativeScale());
                o.fog = half2(ComputeFogFactor(o.cs.z), i.b.z); o.c = i.b.z > 0.5 ? half4(SRGBToLinear(i.c.rgb), i.c.a) : half4(i.c.rgb, 1); return o;
            }
            half4 frag(V i, bool depan : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                Potong(i.uv, i.cs, i.ws.y, true);
                half3 alb = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * (1 + _Detail);
                alb = lerp(alb, dot(alb, half3(0.35, 0.5, 0.15)).xxx * 2.0, _Pudar) * _BaseColor.rgb * lerp(1, i.c.rgb, _WarnaTitik);
                half3 n = normalize(i.n);
                #ifndef _CUTOUT
                half3 tn = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
                if (dot(i.t.xyz, i.t.xyz) > 0.1)
                {
                    half3 b = cross(i.n, i.t.xyz) * i.t.w;
                    n = normalize(tn.x * i.t.xyz + tn.y * b + tn.z * i.n);
                }
                else if (i.fog.y > 0.5)
                {
                    // Tanpa tangen: kerangka dihitung dari perubahan posisi dan UV antarpiksel.
                    float3 px = ddx(i.ws), py = ddy(i.ws); float2 ux = ddx(i.uv), uy = ddy(i.uv);
                    float3 a = cross(py, n), c2 = cross(n, px);
                    float3 tx = a * ux.x + c2 * uy.x, ty = a * ux.y + c2 * uy.y;
                    float k = rsqrt(max(1e-12, max(dot(tx, tx), dot(ty, ty))));
                    n = normalize(tn.x * tx * k + tn.y * ty * k + tn.z * n);
                }
                #endif
                if (!depan) n = -n;
                if (_Goyang > 0.001) n = normalize(lerp(n, half3(0, 1, -0.25), 0.62)); // dedaunan menerima cahaya merata
                alb = lerp(alb, alb * 0.35 + _Salju.rgb * 0.65, _Salju.a * smoothstep(0.55, 0.9, n.y));
                BidangTQ b; b.alb = alb; b.n = n; b.logam = _Logam; b.pantul = _Pantul; b.tembus = _TembusCahaya; b.bungkus = _Goyang > 0.001 ? 0.4 : 0.18;
                #ifdef _CUTOUT
                b.kasar = saturate(_Kasar); b.ao = i.c.a;
                #else
                half3 sifat = SAMPLE_TEXTURE2D(_SifatMap, sampler_LinearRepeat, i.uv).rgb;
                b.kasar = saturate(sifat.r * _Kasar); b.ao = min(i.c.a, sifat.g);
                if (_Genang > 0.5)
                {
                    half basah, g = GenangTQ(i.ws, normalize(i.n).y, sifat.b, basah);
                    b.alb *= lerp(1, 0.62, max(g, basah * 0.8)); b.kasar = lerp(b.kasar * lerp(1, 0.6, basah), 0.04, g); b.n = normalize(lerp(n, half3(0, 1, 0), g)); b.ao = lerp(b.ao, 1, g); b.pantul = max(b.pantul, g * 0.3);
                }
                #endif
                half b0; half3 c = SinarTQ(i.cs, i.ws, GetWorldSpaceNormalizeViewDir(i.ws), b, b0);
                c = WarnaZona(c * _Rona.rgb, i.ws);
                c += _Emisi.rgb * lerp(1, i.c.rgb, _EmisiWarna) * SAMPLE_TEXTURE2D(_EmisiMap, sampler_EmisiMap, i.uv).rgb * lerp(1, _TQ_Malam, _EmisiMalam) * _Rona.rgb;
                return half4(MixFog(c, i.fog.x), 1);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i);
                o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(PosisiTQ(i.p, i.b), TransformObjectToWorldNormal(i.n), _LightDirection)));
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap); return o;
            }
            half4 frag(V i) : SV_Target { Potong(i.uv, i.cs, 0, false); return 0; }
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
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; float3 ws:TEXCOORD2; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.ws = PosisiTQ(i.p, i.b); o.cs = TransformWorldToHClip(o.ws); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); return o; }
            half4 frag(V i) : SV_Target { Potong(i.uv, i.cs, i.ws.y, true); return i.cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; float3 ws:TEXCOORD2; half3 n:TEXCOORD1; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.ws = PosisiTQ(i.p, i.b); o.cs = TransformWorldToHClip(o.ws); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target
            {
                Potong(i.uv, i.cs, i.ws.y, true);
                half3 n = normalize(i.n); half halus = 0;
                // Alfa = kehalusan untuk pantulan layar; permukaan kesat ditulis nol supaya tidak ikut dihitung.
                #ifndef _CUTOUT
                if (_Kasar < 0.8 || _Genang > 0.5)
                {
                    half3 sifat = SAMPLE_TEXTURE2D(_SifatMap, sampler_LinearRepeat, i.uv).rgb;
                    half kasar = saturate(sifat.r * _Kasar), basah = 0, g = _Genang > 0.5 ? GenangTQ(i.ws, n.y, sifat.b, basah) : 0;
                    kasar = lerp(kasar * lerp(1, 0.6, basah), 0.04, g);
                    halus = kasar < 0.62 ? 1 - kasar : 0;
                }
                #endif
                return half4(n, halus);
            }
            ENDHLSL
        }
    }
}
