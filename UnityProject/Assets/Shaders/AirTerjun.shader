Shader "TenseQuest/AirTerjun"
{
    // Tirai air terjun, pancuran, dan kolam kecil: garis buih yang mengalir turun, dihitung dari posisi dunia sehingga tidak perlu UV.
    Properties
    {
        _Derau ("Derau", 2D) = "gray" {}
        _Warna ("Air", Color) = (0.35,0.72,0.85,1)
        _Buih ("Buih", Color) = (1,1,1,1)
        _Laju ("Laju Jatuh", Range(0,3)) = 0.9
        _Pekat ("Pekat", Range(0,1)) = 0.62
        [HDR] _Emisi ("Pijar Malam", Color) = (0.02,0.08,0.12,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-20" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fog
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            CBUFFER_START(UnityPerMaterial) half4 _Warna, _Buih, _Emisi; half _Laju, _Pekat; CBUFFER_END
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(float4 p:POSITION, float3 n:NORMAL)
            {
                V o; o.ws = TransformObjectToWorld(p.xyz); o.n = TransformObjectToWorldNormal(n);
                o.ws += o.n * (0.02 * sin(o.ws.y * 7 + _TQ_Angin.w * 9) * (1 - abs(o.n.y)));
                o.cs = TransformWorldToHClip(o.ws); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag(V i, bool depan : SV_IsFrontFace) : SV_Target
            {
                LubangPandang(i.cs, i.ws.y, 1);
                half3 n = normalize(depan ? i.n : -i.n), v = GetWorldSpaceNormalizeViewDir(i.ws);
                float t = _TQ_Angin.w; half datar = smoothstep(0.55, 0.85, abs(n.y));
                float2 s = normalize(float2(n.z, -n.x) + 1e-4); float u = dot(i.ws.xz, s);
                half a = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, float2(u * 1.05, i.ws.y * 0.085 + t * _Laju * 0.12)).r;
                half b = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, float2(u * 2.3 + 0.37, i.ws.y * 0.15 + t * _Laju * 0.21)).b;
                half jatuh = smoothstep(0.47, 0.64, a * 0.55 + b * 0.5);
                half c1 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, i.ws.xz * 0.16 + t * 0.03).g, c2 = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, i.ws.zx * 0.19 - t * 0.025).b;
                half kolam = 1 - smoothstep(0.0, 0.035, abs(c1 - c2));
                half buih = lerp(jatuh, kolam * 0.6, datar);
                n = normalize(n + half3(a - 0.5, 0, b - 0.5) * 0.5);
                half b0; half3 l = CahayaTQ(i.ws, n, 0.7, b0);
                half fr = pow(1 - saturate(abs(dot(n, v))), 3);
                half3 c = lerp(_Warna.rgb, _Buih.rgb, buih) * l + _TQ_AmbienAtas.rgb * (fr * 0.6);
                half3 h = normalize(v + _MainLightPosition.xyz);
                half sp = pow(saturate(dot(n, h)), 90) * b0;
                c += _MainLightColor.rgb * sp + _Emisi.rgb * _TQ_Malam;
                half al = saturate(_Pekat + buih * 0.34 + fr * 0.3 + sp);
                return half4(MixFog(WarnaZona(c, i.ws), i.fog), al);
            }
            ENDHLSL
        }
    }
}
