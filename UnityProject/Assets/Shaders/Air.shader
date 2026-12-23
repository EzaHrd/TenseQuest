Shader "TenseQuest/Air"
{
    Properties
    {
        _Tepi ("Jarak Tepi", 2D) = "white" {}
        _Derau ("Derau", 2D) = "gray" {}
        _Dangkal ("Dangkal", Color) = (0.35,0.75,0.8,1)
        _Dalam ("Dalam", Color) = (0.08,0.3,0.5,1)
        _Buih ("Buih", Color) = (1,1,1,1)
        [HDR] _Pijar ("Pijar", Color) = (0,0,0,0)
        _Alir ("Arus", Vector) = (0.5,0.12,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry-5" }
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
            #pragma multi_compile_fog
            #include "DuniaBersama.hlsl"
            TEXTURE2D(_Tepi); SAMPLER(sampler_Tepi); TEXTURE2D(_Derau); SAMPLER(sampler_Derau);
            CBUFFER_START(UnityPerMaterial) half4 _Dangkal, _Dalam, _Buih, _Pijar; float4 _Alir; CBUFFER_END
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half fog:TEXCOORD1; };
            V vert(float4 p:POSITION)
            {
                V o; o.ws = TransformObjectToWorld(p.xyz);
                o.ws.y += 0.04 * sin(o.ws.x * 0.9 + _TQ_Angin.w * 1.6) + 0.03 * sin(o.ws.z * 1.3 - _TQ_Angin.w * 1.2);
                o.cs = TransformWorldToHClip(o.ws); o.fog = ComputeFogFactor(o.cs.z); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float t = _TQ_Angin.w; float2 p = i.ws.xz;
                half3 a = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.09 + _Alir.xy * t * 0.06).rgb;
                half3 b = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p.yx * 0.13 - _Alir.xy * t * 0.045).rgb;
                half3 n = normalize(half3((a.r + b.b - 1) * 0.55, 1, (a.b + b.r - 1) * 0.55));
                half jarak = SAMPLE_TEXTURE2D(_Tepi, sampler_Tepi, (p + (a.rb - 0.5) * 0.6 + float2(128, 96)) / float2(256, 192)).a;
                half3 alb = lerp(_Dangkal.rgb, _Dalam.rgb, smoothstep(0.1, 0.9, jarak));
                half b0; half3 l = CahayaTQ(i.ws, n, 0.5, b0);
                half3 v = GetWorldSpaceNormalizeViewDir(i.ws);
                half fr = pow(1 - saturate(dot(n, v)), 3);
                half3 c = alb * l; c = lerp(c, _TQ_AmbienAtas.rgb * 1.5, fr * 0.55);
                half3 h = normalize(v + _MainLightPosition.xyz);
                c += _MainLightColor.rgb * (pow(saturate(dot(n, h)), 220) * 3.0 * b0);
                half pola = a.g * b.g;
                half buih = smoothstep(0.385, 0.45, pola + (1 - smoothstep(0.0, 0.34, jarak + 0.05 * sin(t * 1.4 + p.x))) * 0.42);
                c = lerp(c, _Buih.rgb * l, buih * 0.6);
                c = WarnaZona(c, i.ws) + _Pijar.rgb * (0.35 + pola * 1.6) * lerp(0.5, 1, _TQ_Malam);
                return half4(MixFog(c, i.fog), 1);
            }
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
            #include "DuniaBersama.hlsl"
            float4 vert(float4 p:POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag(float4 p:SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
