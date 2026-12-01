// ============================================================================
//  KROK 6 – efekt Fresnela: poświata krawędzi (rim light).
//    fresnel = (1 − saturate(N·V))^p
//  N·V = 1, gdy patrzymy na powierzchnię prostopadle (środek kuli),
//  N·V → 0 na krawędziach sylwetki. Potęga p zwęża poświatę.
//  Zastosowania: podświetlenie zaznaczonego obiektu, tarcza, duch, szkło, atmosfera planety.
// ============================================================================
Shader "Shadery/06 Fresnel – poświata krawędzi"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor (albedo)", Color) = (0.25, 0.3, 0.4, 1)
        [HDR] _RimColor ("Kolor poświaty (HDR)", Color) = (0.3, 0.8, 1.6, 1)
        _RimPower ("Potęga p (szerokość)", Range(0.5, 10)) = 3
        _RimIntensity ("Siła poświaty", Range(0, 4)) = 1
        _RimLitSideOnly ("Tylko od strony światła (0–1)", Range(0, 1)) = 0
        _ShowFresnel ("Pokaż sam czynnik Fresnela (0–1)", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _RimColor;
            half _RimPower;
            half _RimIntensity;
            half _RimLitSideOnly;
            half _ShowFresnel;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "Assets/Shadery/Shaders/Include/ShaderyLighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half fogFactor    : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert (Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = ShaderyMainLight(input.positionWS);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, _BaseColor.rgb, half3(0.4h, 0.4h, 0.4h), 32.0h, 0.0h);
                color += ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, _BaseColor.rgb, half3(0.4h, 0.4h, 0.4h), 32.0h, 0.0h);
                color += ShaderyAmbient(N, _BaseColor.rgb);

                // --- Fresnel ---
                half NdotV = saturate(dot(N, V));
                half fresnel = pow(1.0h - NdotV, _RimPower);
                // opcjonalnie: poświata tylko po oświetlonej stronie (jak światło konturowe na planie filmowym)
                half litSide = saturate(dot(N, mainLight.direction) * 0.5h + 0.5h);
                fresnel *= lerp(1.0h, litSide, _RimLitSideOnly);

                color += _RimColor.rgb * fresnel * _RimIntensity;
                color = lerp(color, fresnel.xxx, _ShowFresnel);

                color = MixFog(color, input.fogFactor);
                return half4(color, 1.0);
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
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex ShaderyShadowVert
            #pragma fragment ShaderyShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            #include "Assets/Shadery/Shaders/Include/ShaderyPasses.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex ShaderyDepthVert
            #pragma fragment ShaderyDepthFrag
            #pragma multi_compile_instancing
            #include "Assets/Shadery/Shaders/Include/ShaderyPasses.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex ShaderyDepthVert
            #pragma fragment ShaderyDepthNormalsFrag
            #pragma multi_compile_instancing
            #include "Assets/Shadery/Shaders/Include/ShaderyPasses.hlsl"
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
