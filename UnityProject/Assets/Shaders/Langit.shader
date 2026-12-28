Shader "TenseQuest/Langit"
{
    // Langit dari foto HDRI. Dua foto dipadukan mengikuti waktu; matahari, bulan, dan bintang yang berkelip tetap digambar di sini.
    Properties
    {
        _FotoA ("Foto Pertama", 2D) = "black" {}
        _FotoB ("Foto Kedua", 2D) = "black" {}
        _Campur ("Campuran", Range(0,1)) = 0
        _Putar ("Putaran (putaran penuh)", Vector) = (0,0,0,0)
        _Kabut ("Ufuk", Color) = (0.8,0.85,0.9,1)
        [HDR] _Surya ("Surya", Color) = (4,3.4,2.4,1)
        _Bintang ("Bintang", Range(0,1)) = 0
        _Nebula ("Nebula", Color) = (0,0,0,0)
        _Derau ("Derau", 2D) = "gray" {}
        _Laju ("Laju Nebula", Float) = 0.006
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau); TEXTURE2D(_FotoA); TEXTURE2D(_FotoB); SAMPLER(sampler_FotoA);
            half4 _Kabut, _Surya, _Nebula; half _Bintang, _Campur; float _Laju; float4 _TQ_ArahSurya, _Putar;
            struct V { float4 cs:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.cs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float acak(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d); float y = d.y;
                // Foto memuat puncak langit sampai 11,25 derajat di bawah ufuk.
                float u = atan2(d.x, d.z) * INV_TWO_PI + 0.5, w = saturate((asin(clamp(y, -1, 1)) * 57.29578 + 11.25) / 101.25);
                half3 c = SAMPLE_TEXTURE2D_LOD(_FotoA, sampler_FotoA, float2(u - _Putar.x, w), 0).rgb;
                if (_Campur > 0.002) c = lerp(c, SAMPLE_TEXTURE2D_LOD(_FotoB, sampler_FotoA, float2(u - _Putar.y, w), 0).rgb, _Campur);
                c = lerp(c, _Kabut.rgb, smoothstep(0.05, -0.04, y)); // ufuk menyatu dengan kabut
                half awan = saturate(dot(c, half3(0.3, 0.6, 0.1)) * 1.2);
                float s = dot(d, normalize(_TQ_ArahSurya.xyz));
                c += _Surya.rgb * (smoothstep(0.9975, 0.9985, s) + pow(saturate(s), 180) * 0.35 + pow(saturate(s), 10) * 0.06);
                if (_Bintang > 0.01)
                {
                    float3 q = d * 170.0; float h = acak(floor(q));
                    float k = step(0.9972, h) * smoothstep(0.42, 0.05, length(frac(q) - 0.5)) * (0.6 + 0.4 * sin(_TQ_Angin.w * 3 + h * 900));
                    c += k * _Bintang * smoothstep(0.04, 0.3, y) * 1.5 * (1 - awan);
                }
                if (dot(_Nebula.rgb, 1) > 0.01)
                {
                    float2 uv = d.xz / (max(y, 0.0) + 0.22);
                    half n1 = SAMPLE_TEXTURE2D_LOD(_Derau, sampler_Derau, uv * 0.09 + _TQ_Angin.w * _Laju, 0).b;
                    half n2 = SAMPLE_TEXTURE2D_LOD(_Derau, sampler_Derau, uv * 0.23 - _TQ_Angin.w * _Laju * 0.6, 0).r;
                    c += _Nebula.rgb * (pow(abs(n1), 2.2) * n2 * 2.0) * smoothstep(0.02, 0.35, y);
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
