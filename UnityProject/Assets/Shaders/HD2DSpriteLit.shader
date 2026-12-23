Shader "TenseQuest/HD2DSpriteLit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Cutoff ("Alpha Cutoff", Range(0.05, 0.9)) = 0.35
        _ShadowWrap ("Warm Diffuse Wrap", Range(0.0, 0.5)) = 0.28
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "TransparentCutout"
            "Queue" = "AlphaTest"
        }

        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        float3 ApplySpriteFlipOS(float3 posOS)
        {
            float2 flip = (abs(unity_SpriteProps.x) > 0.001 && abs(unity_SpriteProps.y) > 0.001)
                ? unity_SpriteProps.xy
                : float2(1.0, 1.0);
            return float3(posOS.xy * flip, posOS.z);
        }

        half4 ApplySpriteRendererColor(half4 vtxColor, half4 baseColor)
        {
            half4 srCol = (unity_SpriteColor.a > 0.001 || dot(unity_SpriteColor.rgb, unity_SpriteColor.rgb) > 0.0001)
                ? half4(unity_SpriteColor)
                : half4(1.0h, 1.0h, 1.0h, 1.0h);
            return vtxColor * baseColor * srCol;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
                float3 positionWS : TEXCOORD1;
                half3 normalWS    : TEXCOORD2;
                half fogFactor    : TEXCOORD3;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Cutoff;
                half _ShadowWrap;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 flippedOS = ApplySpriteFlipOS(IN.positionOS.xyz);
                VertexPositionInputs posInputs = GetVertexPositionInputs(flippedOS);
                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                half3 rawNormal = TransformObjectToWorldNormal(IN.normalOS);
                OUT.normalWS = normalize(lerp(rawNormal, half3(0.0h, 1.0h, -0.35h), 0.58h));
                OUT.uv = IN.uv;
                OUT.color = ApplySpriteRendererColor(IN.color, _BaseColor);
                OUT.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * IN.color;
                clip(tex.a - _Cutoff);

                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half ndotl = saturate((dot(IN.normalWS, mainLight.direction) + _ShadowWrap) / (1.0h + _ShadowWrap));
                half3 ambient = SampleSH(IN.normalWS);
                half3 direct = mainLight.color * (ndotl * lerp(0.48h, 1.0h, mainLight.shadowAttenuation));
                half3 totalLight = ambient + direct;

                #ifdef _ADDITIONAL_LIGHTS
                uint lightCount = GetAdditionalLightsCount();
                for (uint li = 0u; li < lightCount; ++li)
                {
                    Light addLight = GetAdditionalLight(li, IN.positionWS);
                    half atten = addLight.distanceAttenuation * addLight.shadowAttenuation;
                    totalLight += addLight.color * (atten * 0.85h);
                }
                #endif

                half3 rgb = tex.rgb * totalLight;
                rgb = MixFog(rgb, IN.fogFactor);
                return half4(rgb, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex vertShadow
            #pragma fragment fragShadow

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half alpha        : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Cutoff;
                half _ShadowWrap;
            CBUFFER_END

            float3 _LightDirection;

            Varyings vertShadow(Attributes IN)
            {
                Varyings OUT;
                float3 flippedOS = ApplySpriteFlipOS(IN.positionOS.xyz);
                float3 posWS = TransformObjectToWorld(flippedOS);
                float3 normWS = TransformObjectToWorldNormal(IN.normalOS);
                float4 posCS = TransformWorldToHClip(ApplyShadowBias(posWS, normWS, _LightDirection));
                #if UNITY_REVERSED_Z
                posCS.z = min(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                posCS.z = max(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                OUT.positionCS = posCS;
                OUT.uv = IN.uv;
                OUT.alpha = ApplySpriteRendererColor(IN.color, _BaseColor).a;
                return OUT;
            }

            half4 fragShadow(Varyings IN) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).a * IN.alpha;
                clip(a - _Cutoff);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma vertex vertDepth
            #pragma fragment fragDepth

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                half4 color       : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half alpha        : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Cutoff;
                half _ShadowWrap;
            CBUFFER_END

            Varyings vertDepth(Attributes IN)
            {
                Varyings OUT;
                float3 flippedOS = ApplySpriteFlipOS(IN.positionOS.xyz);
                OUT.positionCS = TransformObjectToHClip(flippedOS);
                OUT.uv = IN.uv;
                OUT.alpha = ApplySpriteRendererColor(IN.color, _BaseColor).a;
                return OUT;
            }

            half4 fragDepth(Varyings IN) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).a * IN.alpha;
                clip(a - _Cutoff);
                return 0;
            }
            ENDHLSL
        }
    }
}
