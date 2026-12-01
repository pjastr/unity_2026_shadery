// ============================================================================
//  KROK 9 – alpha clipping: efekt rozpuszczania (dissolve).
//    clip(x) – odrzuca piksel, gdy x < 0 (piksel nie jest rysowany, nie zapisuje głębi).
//    Tu: x = szum − postęp → wraz ze wzrostem postępu znika coraz więcej pikseli.
//  Krawędź dziury świeci (emisja HDR), gdy szum jest tuż nad progiem.
//  Ta sama funkcja wycinania działa w ShadowCaster → dziury są też w cieniu.
//  Obiekt pozostaje nieprzezroczysty (Opaque, kolejka AlphaTest) – nie trzeba sortowania.
// ============================================================================
Shader "Shadery/09 Rozpuszczanie (alpha clip)"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor (albedo)", Color) = (0.8, 0.75, 0.7, 1)
        [NoScaleOffset] _NoiseMap ("Szum (skala szarości)", 2D) = "gray" {}
        _NoiseScale ("Skala szumu", Range(0.2, 5)) = 1
        _Progress ("Postęp rozpuszczania", Range(0, 1)) = 0.4
        _EdgeWidth ("Szerokość krawędzi", Range(0, 0.2)) = 0.06
        [HDR] _EdgeColor ("Kolor krawędzi (HDR)", Color) = (4, 1.2, 0.2, 1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_NoiseMap);
        SAMPLER(sampler_NoiseMap);

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float _NoiseScale;
            half _Progress;
            half _EdgeWidth;
            half4 _EdgeColor;
        CBUFFER_END

        half ShaderyDissolveNoise(float2 uv)
        {
            return SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, uv * _NoiseScale).r;
        }

        // Wspólne wycinanie – używane też przez ShadowCaster / DepthOnly (ShaderyPasses.hlsl)
        #define SHADERY_USE_CLIP 1
        void ShaderyClip(float2 uv)
        {
            // * 1.01 – przy postępie 1 znika naprawdę wszystko
            clip(ShaderyDissolveNoise(uv) - _Progress * 1.01h);
        }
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
                output.uv = input.uv;
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input, FRONT_FACE_TYPE isFrontFace : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                ShaderyClip(input.uv);                                   // (1) wycięcie

                half3 N = normalize(input.normalWS);
                N = IS_FRONT_VFACE(isFrontFace, N, -N);                  // wnętrze widoczne przez dziury
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = ShaderyMainLight(input.positionWS);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, _BaseColor.rgb, half3(0.3h, 0.3h, 0.3h), 32.0h, 0.0h);
                color += ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, _BaseColor.rgb, half3(0.3h, 0.3h, 0.3h), 32.0h, 0.0h);
                color += ShaderyAmbient(N, _BaseColor.rgb);

                // (2) świecąca krawędź: szum tuż nad progiem
                half distanceToEdge = ShaderyDissolveNoise(input.uv) - _Progress;
                half edge = (1.0h - smoothstep(0.0h, max(_EdgeWidth, 0.0001h), distanceToEdge)) * step(0.001h, _Progress);
                color += _EdgeColor.rgb * edge;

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
