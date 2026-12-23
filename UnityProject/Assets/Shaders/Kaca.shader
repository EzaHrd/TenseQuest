Shader "TenseQuest/Kaca"
{
    Properties
    {
        _BaseColor ("Warna", Color) = (0.6,0.85,0.9,0.28)
        [HDR] _Emisi ("Cahaya Dalam Malam", Color) = (1,0.7,0.35,1)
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
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor, _Emisi; CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; };
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.fog = ComputeFogFactor(o.cs.z); return o; }
            half4 frag(V i) : SV_Target
            {
                LubangPandang(i.cs, i.ws.y, 1);
                half3 n = normalize(i.n), v = GetWorldSpaceNormalizeViewDir(i.ws);
                half b0; half3 l = CahayaTQ(i.ws, n, 0.6, b0);
                half fr = pow(1 - saturate(abs(dot(n, v))), 3);
                // Pantulan langit miring yang bergeser saat kamera bergerak, ciri khas kaca bergambar.
                float g = frac((i.ws.x + i.ws.z) * 0.22 + i.ws.y * 0.32 + dot(v.xz, float2(0.6, 0.4)));
                half kilat = smoothstep(0.0, 0.05, g) * (1 - smoothstep(0.16, 0.2, g)) + 0.5 * smoothstep(0.26, 0.28, g) * (1 - smoothstep(0.31, 0.33, g));
                half3 c = _BaseColor.rgb * l + _TQ_AmbienAtas.rgb * fr;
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
