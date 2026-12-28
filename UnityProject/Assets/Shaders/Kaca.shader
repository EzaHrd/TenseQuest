Shader "TenseQuest/Kaca"
{
    Properties
    {
        _BaseColor ("Warna", Color) = (0.6,0.85,0.9,0.28)
        [HDR] _Emisi ("Cahaya Dalam Malam", Color) = (1,0.7,0.35,1)
        _Titik ("Warna Titik sRGB", Range(0,1)) = 0
        _Alir ("Mengalir ke Bawah", Range(0,2)) = 0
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
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fog
            #include "DuniaBersama.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor, _Emisi; half _Titik, _Alir; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; };
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; half3 c:COLOR; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.cs.z); o.c = _BaseColor.rgb * lerp(1, SRGBToLinear(i.c.rgb), _Titik); return o; }
            half4 frag(V i) : SV_Target
            {
                LubangPandang(i.cs, i.ws.y, 1);
                half3 n = normalize(i.n), v = GetWorldSpaceNormalizeViewDir(i.ws);
                half b0; half3 l = CahayaTQ(i.ws, n, 0.6, b0);
                half fr = pow(1 - saturate(abs(dot(n, v))), 3);
                // Pantulan langit miring yang bergeser saat kamera bergerak, ciri khas kaca bergambar.
                float g = frac((i.ws.x + i.ws.z) * 0.22 + i.ws.y * (0.32 + _Alir) + _TQ_Angin.w * _Alir * 1.2 + dot(v.xz, float2(0.6, 0.4)));
                half kilat = smoothstep(0.0, 0.05, g) * (1 - smoothstep(0.16, 0.2, g)) + 0.5 * smoothstep(0.26, 0.28, g) * (1 - smoothstep(0.31, 0.33, g));
                half3 c = i.c * l + PantulLangitTQ(reflect(-v, n), 0.05) * (0.10 + fr * 0.9);
                c += (kilat * 0.35) * (l + 0.2);
                half3 h = normalize(v + _MainLightPosition.xyz);
                half sp = pow(saturate(dot(n, h)), 120) * b0;
                c += _MainLightColor.rgb * sp * 2 + _Emisi.rgb * _TQ_Malam * 0.7;
                half a = saturate(_BaseColor.a + fr * 0.5 + kilat * 0.16 + sp + _TQ_Malam * 0.22);
                return half4(MixFog(WarnaZona(c, i.ws), i.fog), a);
            }
            ENDHLSL
        }
    }
}
