// ============================================================================
//  KROK 12 – mapa normalnych (normal mapping) w przestrzeni stycznej.
//  Tekstura RGB przechowuje wektor normalnej względem powierzchni (tangent space):
//    R → wzdłuż stycznej T (kierunek U), G → wzdłuż bistycznej B (kierunek V), B → wzdłuż normalnej N.
//  Macierz TBN (T, B, N w przestrzeni świata) przelicza go do świata:  n = T·x + B·y + N·z.
//  Płaska siatka dostaje szczegóły (cegły, rysy) bez dodatkowych wierzchołków.
//  Teksturę trzeba zaimportować jako Texture Type = Normal map.
// ============================================================================
Shader "Shadery/12 Mapa normalnych"
{
    Properties
    {
        [MainTexture] _BaseMap ("Tekstura (albedo)", 2D) = "white" {}
        [MainColor] _BaseColor ("Kolor", Color) = (1, 1, 1, 1)
        [Normal][NoScaleOffset] _BumpMap ("Mapa normalnych", 2D) = "bump" {}
        _BumpScale ("Siła mapy normalnych", Range(0, 2)) = 1
        _SpecularColor ("Kolor odbłysku", Color) = (1, 1, 1, 1)
        _SpecStrength ("Siła odbłysku", Range(0, 2)) = 0.6
        _Shininess ("Połysk – wykładnik n", Range(1, 256)) = 40
        _ShowNormals ("Pokaż normalne jako kolor (0–1)", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap);
        SAMPLER(sampler_BumpMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _BumpScale;
            half4 _SpecularColor;
            half _SpecStrength;
            half _Shininess;
            half _ShowNormals;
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
                float4 tangentOS  : TANGENT;       // xyz = styczna, w = znak bistycznej (±1)
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float4 tangentWS  : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
                half fogFactor    : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert (Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);

                // normalna i styczna w świecie (URP liczy też znak przy ujemnej skali)
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.normalWS = normalInputs.normalWS;
                output.tangentWS = float4(normalInputs.tangentWS, input.tangentOS.w * GetOddNegativeScale());

                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                // (1) normalna z tekstury (tangent space), siła = _BumpScale
                half4 packedNormal = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv);
                half3 normalTS = UnpackNormalScale(packedNormal, _BumpScale);

                // (2) macierz TBN i przeliczenie do świata
                float3 bitangentWS = input.tangentWS.w * cross(input.normalWS, input.tangentWS.xyz);
                half3x3 tangentToWorld = half3x3(input.tangentWS.xyz, bitangentWS, input.normalWS);
                half3 N = normalize(TransformTangentToWorld(normalTS, tangentToWorld));

                // (3) zwykłe oświetlenie – tylko z nową normalną
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half3 specColor = _SpecularColor.rgb * _SpecStrength;

                Light mainLight = ShaderyMainLight(input.positionWS);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, albedo, specColor, _Shininess, 0.0h);
                color += ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, albedo, specColor, _Shininess, 0.0h);
                color += ShaderyAmbient(N, albedo);
                color = MixFog(color, input.fogFactor);

                color = lerp(color, N * 0.5h + 0.5h, _ShowNormals);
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
