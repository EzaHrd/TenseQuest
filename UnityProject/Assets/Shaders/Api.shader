Shader "TenseQuest/Api"
{
    // Lidah api obor dan tungku: bentuknya meliuk, tepinya terkikis derau yang naik, tengahnya paling terang.
    Properties
    {
        _Derau ("Derau", 2D) = "gray" {}
        [HDR] _Inti ("Inti", Color) = (2.3,1.55,0.55,1)
        [HDR] _Tepi ("Tepi", Color) = (1.7,0.42,0.05,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            CBUFFER_START(UnityPerMaterial) half4 _Inti, _Tepi; CBUFFER_END
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; half fog:TEXCOORD2; };
            V vert(float4 p:POSITION, float3 n:NORMAL)
            {
                V o; o.ws = TransformObjectToWorld(p.xyz); o.n = TransformObjectToWorldNormal(n);
                float f = o.ws.y * 6 - _TQ_Angin.w * 9 + dot(TransformObjectToWorld(0).xz, 1.7);
                o.ws.xz += float2(sin(f), cos(f * 1.3)) * 0.035 + o.n.xz * (0.03 * sin(f * 2.1));
                o.cs = TransformWorldToHClip(o.ws); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 v = GetWorldSpaceNormalizeViewDir(i.ws); half k = saturate(abs(dot(normalize(i.n), v)));
                half d = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, float2((i.ws.x + i.ws.z) * 0.55, i.ws.y * 0.4 - _TQ_Angin.w * 0.75)).r;
                clip(k * 1.6 - d * 0.95);
                half3 c = lerp(_Tepi.rgb, _Inti.rgb, smoothstep(0.35, 0.95, k + (0.5 - d) * 0.6));
                return half4(MixFog(WarnaZona(c, i.ws), i.fog), 1);
            }
            ENDHLSL
        }
    }
}
