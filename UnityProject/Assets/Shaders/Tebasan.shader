Shader "TenseQuest/Tebasan"
{
    // Bentuk cahaya pertarungan bergaya anime: 0 sabit tebasan, 1 pita jejak senjata, 2 sinar laser, 3 dinding kejut melingkar, 4 piringan pusaran, 5 inti pekat.
    Properties
    {
        [HDR] _Warna ("Warna", Color) = (0.3,1.2,2.4,1)
        [HDR] _Inti ("Inti", Color) = (3,3,3,1)
        _Derau ("Derau", 2D) = "gray" {}
        _Gaya ("Gaya", Float) = 0
        _Maju ("Maju", Float) = 1
        _Ekor ("Ekor", Float) = 0.8
        _Pudar ("Pudar", Range(0,1)) = 1
        _Padat ("Padat", Range(0,1)) = 0.55
        _Acak ("Acak", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            CBUFFER_START(UnityPerMaterial) half4 _Warna, _Inti; float _Gaya, _Maju, _Ekor, _Pudar, _Padat, _Acak; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; return o; }
            float D(float2 uv) { return saturate((SAMPLE_TEXTURE2D_LOD(_Derau, sampler_Derau, uv, 0).b - 0.25) * 2); }
            half4 frag(V i) : SV_Target
            {
                float2 uv = i.uv; float w = _TQ_Angin.w, a = 0, inti = 0;
                if (_Gaya < 0.5)
                {
                    float d = _Maju - uv.x, badan = step(0, d) * saturate(1 - d / _Ekor), n = D(float2(uv.x * 0.7 + _Acak, uv.y * 0.35));
                    a = smoothstep(0, 0.10, badan * 1.7 - n * (1.25 - uv.y * 0.6)) * smoothstep(0, 0.12, uv.y - (1 - badan) * 0.5);
                    inti = smoothstep(0.66, 0.70, uv.y) * smoothstep(0.25, 0.45, badan) + smoothstep(0.10, 0.02, d) * 0.8;
                    a *= smoothstep(1, 0.985, uv.y);
                }
                else if (_Gaya < 1.5)
                {
                    float n = D(float2(uv.x * 0.6 - w * 0.7 + _Acak, uv.y * 0.4));
                    a = smoothstep(0, 0.2, uv.x * 1.5 - n * (1.3 - uv.y)) * smoothstep(0, 0.35, uv.y);
                    inti = smoothstep(0.78, 0.84, uv.y) * uv.x;
                }
                else if (_Gaya < 2.5)
                {
                    float y = abs(uv.y * 2 - 1), n = D(float2(uv.x * _Ekor * 0.25 - w * 2.2, uv.y * 0.25 + _Acak));
                    float tepi = 0.55 + 0.35 * n;
                    a = smoothstep(tepi, tepi - 0.35, y) * smoothstep(_Maju, _Maju - 0.02, uv.x);
                    inti = smoothstep(0.24, 0.10, y);
                }
                else if (_Gaya < 3.5)
                {
                    float n = D(float2(uv.x * 3 + _Acak, uv.y * 0.35 - w * 0.6)), y = uv.y;
                    a = smoothstep(0, 0.25, (1 - y) * 1.25 - n * (0.4 + 0.9 * (1 - _Pudar))) * smoothstep(0, 0.02, y);
                    inti = smoothstep(0.14, 0.04, y) * 0.6; a *= 0.55;
                }
                else
                {
                    float2 q = uv * 2 - 1; float r = length(q), s = atan2(q.y, q.x) / 6.2832;
                    float n = D(float2(s * 2 + r * 1.3 - w * 0.35, r * 0.6 - w * 0.25 + _Acak));
                    a = smoothstep(0.30, 0.38, r) * smoothstep(1, 0.45, r) * smoothstep(0.25, 0.75, n + (0.55 - r) * 0.7);
                    inti = smoothstep(0.52, 0.36, r) * 0.9;
                }
                if (_Gaya > 4.5) { a = 1; inti = 0; }
                a *= _Pudar;
                half3 c = lerp(_Warna.rgb, _Inti.rgb, saturate(inti));
                return half4(c * a, a * _Padat);
            }
            ENDHLSL
        }
    }
}
