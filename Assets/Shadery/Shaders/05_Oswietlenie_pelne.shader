// ============================================================================
//  KROK 5 – kompletny shader oświetlany (szablon do własnych shaderów):
//    • cienie słońca (odbieranie) – słowa kluczowe _MAIN_LIGHT_SHADOWS…,
//    • światła dodatkowe Point / Spot – _ADDITIONAL_LIGHTS, _CLUSTER_LIGHT_LOOP (Forward+),
//    • mgła – Fog.hlsl (ComputeFogFactor / MixFog),
//    • przebiegi ShadowCaster, DepthOnly, DepthNormals.
//  URP sam włącza właściwe słowa kluczowe (wg URP Asset i świateł w scenie);
//  shader musi je tylko ZADEKLAROWAĆ (#pragma multi_compile …).
// ============================================================================
Shader "Shadery/05 Oświetlenie – cienie i wiele świateł"
{
    Properties
    {
        [MainTexture] _BaseMap ("Tekstura (albedo)", 2D) = "white" {}
        [MainColor] _BaseColor ("Kolor (albedo)", Color) = (0.8, 0.8, 0.8, 1)
        _SpecularColor ("Kolor odbłysku", Color) = (1, 1, 1, 1)
        _SpecStrength ("Siła odbłysku", Range(0, 2)) = 0.5
        _Shininess ("Połysk – wykładnik n", Range(1, 256)) = 48
        _AmbientStrength ("Światło otoczenia", Range(0, 1)) = 1
        _ShadowStrength ("Odbieranie cieni (0 = wył.)", Range(0, 1)) = 1
        _AdditionalLightsStrength ("Światła dodatkowe (0 = wył.)", Range(0, 1)) = 1
        [HDR] _EmissionColor ("Emisja (HDR)", Color) = (0, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _SpecularColor;
            half _SpecStrength;
            half _Shininess;
            half _AmbientStrength;
            half _ShadowStrength;
            half _AdditionalLightsStrength;
            half4 _EmissionColor;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // --- słowa kluczowe URP (warianty shadera) ---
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
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                half fogFactor    : TEXCOORD3;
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
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);      // siła mgły wg odległości
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half3 specColor = _SpecularColor.rgb * _SpecStrength;

                // światło główne + cień z mapy cieni (kaskady wg URP Asset)
                Light mainLight = ShaderyMainLight(input.positionWS);
                mainLight.shadowAttenuation = lerp(1.0h, mainLight.shadowAttenuation, _ShadowStrength);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, albedo, specColor, _Shininess, 0.0h);

                // światła dodatkowe (Point / Spot)
                color += _AdditionalLightsStrength *
                         ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, albedo, specColor, _Shininess, 0.0h);

                // otoczenie + emisja
                color += ShaderyAmbient(N, albedo) * _AmbientStrength;
                color += _EmissionColor.rgb;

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
