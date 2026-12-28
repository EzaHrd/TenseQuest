Shader "TenseQuest/Efek"
{
    Properties
    {
        _MainTex ("Tekstur", 2D) = "white" {}
        [HDR] _Warna ("Warna", Color) = (1,1,1,1)
        [Enum(UnityEngine.Rendering.BlendMode)] _Asal ("Asal", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _Tuju ("Tuju", Float) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTes ("ZTest", Float) = 4
        _Geser ("Maju ke Kamera", Float) = 0
        _Lunak ("Tepi Lembut (meter)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend [_Asal] [_Tuju] ZWrite Off Cull Off ZTest [_ZTes]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "DuniaBersama.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; half4 _Warna; half _Asal, _Tuju, _ZTes, _Geser, _Lunak; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; half fog:TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.p.xyz);
                ws += normalize(_WorldSpaceCameraPos - ws) * _Geser;
                o.cs = TransformWorldToHClip(ws); o.uv = TRANSFORM_TEX(i.uv, _MainTex); o.fog = ComputeFogFactor(o.cs.z);
                half4 s = (unity_SpriteColor.a > 0.001 || dot(unity_SpriteColor.rgb, unity_SpriteColor.rgb) > 0.0001) ? half4(unity_SpriteColor) : half4(1, 1, 1, 1);
                o.c = i.c * _Warna * s; return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.c;
                // Asap memudar sebelum menyentuh tanah atau dinding, jadi tidak ada garis potong. Hanya di mutu Tinggi.
                if (_Lunak > 0.001 && _TQ_PantulSet.z > 0.5)
                    c.a *= saturate((LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.cs)), _ZBufferParams) - i.cs.w) / _Lunak);
                if (_Tuju < 1.5) c.a *= saturate(i.fog * 0.5 + ComputeFogIntensity(i.fog)); else c.rgb = MixFog(c.rgb, i.fog);
                return c;
            }
            ENDHLSL
        }
    }
}
