Shader "TenseQuest/Langit"
{
    Properties
    {
        _Atas ("Atas", Color) = (0.2,0.45,0.85,1)
        _Tengah ("Tengah", Color) = (0.6,0.8,0.95,1)
        _Bawah ("Ufuk", Color) = (0.95,0.85,0.7,1)
        _Awan ("Awan", Color) = (1,1,1,0.8)
        _AwanGelap ("Awan Teduh", Color) = (0.6,0.65,0.8,1)
        [HDR] _Surya ("Surya", Color) = (4,3.4,2.4,1)
        _Bintang ("Bintang", Range(0,1)) = 0
        _Nebula ("Nebula", Color) = (0,0,0,0)
        _Derau ("Derau", 2D) = "gray" {}
        _Laju ("Laju Awan", Float) = 0.006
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
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            half4 _Atas, _Tengah, _Bawah, _Awan, _AwanGelap, _Surya, _Nebula; half _Bintang; float _Laju; float4 _TQ_ArahSurya;
            struct V { float4 cs:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.cs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float acak(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d); float y = d.y;
                half3 c = lerp(_Bawah.rgb, _Tengah.rgb, smoothstep(-0.02, 0.22, y));
                c = lerp(c, _Atas.rgb, smoothstep(0.15, 0.75, y));
                float s = dot(d, normalize(_TQ_ArahSurya.xyz));
                c += _Surya.rgb * (smoothstep(0.9975, 0.9985, s) + pow(saturate(s), 180) * 0.35 + pow(saturate(s), 10) * 0.06);
                if (_Bintang > 0.01)
                {
                    float3 q = d * 170.0; float h = acak(floor(q));
                    float k = step(0.9965, h) * smoothstep(0.5, 0.1, length(frac(q) - 0.5)) * (0.6 + 0.4 * sin(_TQ_Angin.w * 3 + h * 900));
                    c += k * _Bintang * smoothstep(0.02, 0.3, y) * 1.6;
                }
                float2 uv = d.xz / (max(y, 0.0) + 0.22);
                half n1 = SAMPLE_TEXTURE2D_LOD(_Derau, sampler_Derau, uv * 0.09 + _TQ_Angin.w * _Laju, 0).b;
                half n2 = SAMPLE_TEXTURE2D_LOD(_Derau, sampler_Derau, uv * 0.23 - _TQ_Angin.w * _Laju * 0.6, 0).r;
                c += _Nebula.rgb * (pow(n1, 2.2) * n2 * 2.6) * smoothstep(-0.05, 0.3, y);
                half a = smoothstep(0.50, 0.72, n1 * 0.68 + n2 * 0.38) * smoothstep(0.0, 0.16, y);
                half3 aw = lerp(_AwanGelap.rgb, _Awan.rgb, smoothstep(0.48, 0.8, n1 * 0.5 + n2 * 0.5 + s * 0.12));
                c = lerp(c, aw, a * _Awan.a);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
