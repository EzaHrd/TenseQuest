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
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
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
                half3 e = SAMPLE_TEXTURE2D(_Derau, sampler_Derau, p * 0.31 + float2(t * 0.022, -t * 0.03)).rgb;
                half3 n = normalize(half3((a.r + b.b - 1) * 0.42 + (e.r - 0.5) * 0.3, 1, (a.b + b.r - 1) * 0.42 + (e.b - 0.5) * 0.3));
                half jarak = SAMPLE_TEXTURE2D(_Tepi, sampler_Tepi, (p + (a.rb - 0.5) * 0.6 + float2(128, 96)) / float2(256, 192)).a;
                half3 alb = lerp(_Dangkal.rgb, _Dalam.rgb, smoothstep(0.1, 0.9, jarak));
                half b0; half3 l = CahayaTQ(i.ws, n, 0.5, b0);
                half3 v = GetWorldSpaceNormalizeViewDir(i.ws);
                half fr = pow(1 - saturate(dot(n, v)), 3);
                half3 c = alb * l; 
                // Pantulan langit: makin miring pandangan, makin seperti cermin.
                half3 nr = normalize(half3(n.x * 0.35, 1, n.z * 0.35)); // riak untuk pantulan lebih tenang daripada riak untuk kilau
                half3 r = reflect(-v, nr); r.y = abs(r.y);
                c = lerp(c, PantulTQ(i.cs + float4(n.xz * 26, 0, 0), i.ws, r, 0.08), saturate(0.10 + fr * 0.80));
                half3 h = normalize(v + _MainLightPosition.xyz);
                c += _MainLightColor.rgb * (pow(saturate(dot(n, h)), 220) * 3.0 * b0);
                half pola = a.g * b.g, tepi = 1 - smoothstep(0.05, 0.5, jarak), dekat = saturate(1.6 - length(i.ws - _WorldSpaceCameraPos) * 0.028);
                // Jaring cahaya tipis di permukaan dan cincin buih yang merayap ke tepi.
                half jaring = (1 - smoothstep(0.0, 0.03 + 0.05 * tepi, abs(a.g - b.g))) * lerp(0.22, 0.5, 1 - smoothstep(0.2, 0.9, jarak)) * dekat;
                half gel = frac(jarak * 3.2 + t * 0.16 + (e.g - 0.5) * 0.5);
                half buih = max(tepi * tepi * smoothstep(0.5, 0.62, e.g * 0.5 + tepi * 0.52), smoothstep(0.80, 0.90, gel) * (1 - smoothstep(0.93, 1.0, gel)) * tepi * 0.8);
                c = lerp(c, _Buih.rgb * l, saturate(buih * 0.75 + jaring));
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
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DuniaBersama.hlsl"
            float4 vert(float4 p:POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag() : SV_Target { return half4(0, 1, 0, 0.92); }
            ENDHLSL
        }
    }
}
