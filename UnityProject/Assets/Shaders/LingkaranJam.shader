Shader "TenseQuest/LingkaranJam"
{
    // Lingkaran sihir berbentuk muka jam di tanah: gerigi, garis jam, dua jarum, dan bidang yang terisi searah jarum jam.
    Properties
    {
        [HDR] _Warna ("Warna", Color) = (0.4,1.4,2.4,1)
        _Isi ("Isi", Range(0,1)) = 0
        _Jarum ("Putaran Jarum", Float) = 0
        _Pudar ("Pudar", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One OneMinusSrcAlpha ZWrite Off Cull Off Offset -2, -40
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DuniaBersama.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Warna; float _Isi, _Jarum, _Pudar; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i) { V o; float3 ws = TransformObjectToWorld(i.p.xyz); ws += normalize(_WorldSpaceCameraPos - ws) * 0.10; o.cs = TransformWorldToHClip(ws); o.uv = i.uv * 2 - 1; return o; }
            float Garis(float d, float t) { float f = fwidth(d) + 0.002; return smoothstep(t + f, t - f * 0.2, abs(d)); }
            float Ruas(float2 p, float2 b, float t) { float h = saturate(dot(p, b) / dot(b, b)); return Garis(length(p - b * h), t * (1.4 - h)); }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.uv; float r = length(p), s = atan2(p.x, p.y) / 6.2832; s += s < 0 ? 1 : 0;
                float w = _TQ_Angin.w, a = 0;
                float gigi = 0.925 + 0.035 * smoothstep(-0.25, 0.25, sin((s + w * 0.02) * 6.2832 * 24));
                a += Garis(r - gigi, 0.008) + Garis(r - 0.86, 0.010) + Garis(r - 0.62, 0.005) + Garis(r - 0.20, 0.006);
                float j = abs(frac(s * 12 + 0.5) - 0.5) / 12 * 6.2832 * r, besar = step(frac(s * 4 + 0.125), 0.25);
                a += smoothstep(0.020 + 0.012 * besar, 0.012, j) * step(0.68 - 0.05 * besar, r) * step(r, 0.81);
                float m = abs(frac(s * 60 + 0.5) - 0.5) / 60 * 6.2832 * r;
                a += smoothstep(0.009, 0.004, m) * step(0.82, r) * step(r, 0.86) * 0.8;
                float q = _Jarum * 6.2832; a += Ruas(p, float2(sin(q), cos(q)) * 0.60, 0.018);
                q = _Jarum * 6.2832 / 12; a += Ruas(p, float2(sin(q), cos(q)) * 0.40, 0.026);
                a = saturate(a);
                float isi = step(s, _Isi) * step(r, 0.86) * (0.16 + 0.22 * r), pendar = smoothstep(1, 0.75, r) * 0.10 + smoothstep(0.09, 0, abs(r - 0.88)) * 0.25;
                float t = saturate(a + isi + pendar) * _Pudar * step(r, 1);
                half3 c = lerp(_Warna.rgb, half3(2.2, 2.2, 2.2), a * 0.2);
                return half4(c * t, t * 0.5);
            }
            ENDHLSL
        }
    }
}
