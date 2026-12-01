// ============================================================================
//  KROK 16 – komunikacja skrypt C# → shader.
//  • Zmienna GLOBALNA _Shadery_InteractorPos (poza CBUFFER materiału) – ustawia ją
//    skrypt GlobalInteractor: Shader.SetGlobalVector(...). Widzą ją wszystkie shadery.
//    Tu: obiekty odginają się od kuli i świecą w jej pobliżu (trawa, krzaki, pole minowe).
//  • _BaseColor – wartość MATERIAŁU; skrypt PropertyBlockColor zmienia ją dla jednego
//    renderera przez MaterialPropertyBlock (bez kopiowania materiału).
//  Skrypty mają [ExecuteAlways] – efekt widać w trybie edycji: przesuń kulę w oknie Scene.
// ============================================================================
Shader "Shadery/16 Interakcja – skrypt i shader"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor", Color) = (0.35, 0.75, 0.35, 1)
        [HDR] _GlowColor ("Świecenie przy kuli (HDR)", Color) = (2.0, 1.0, 0.2, 1)
        _BendStrength ("Siła odgięcia (m)", Range(0, 2)) = 0.6
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _GlowColor;
            float _BendStrength;
        CBUFFER_END

        // Zmienna globalna: xyz = pozycja kuli w świecie, w = promień działania
        float4 _Shadery_InteractorPos;

        // 0…1 – jak blisko kuli jest punkt (w płaszczyźnie XZ)
        float ShaderyInfluence(float3 positionWS)
        {
            float2 toPoint = positionWS.xz - _Shadery_InteractorPos.xz;
            return saturate(1.0 - length(toPoint) / max(_Shadery_InteractorPos.w, 0.001));
        }

        #define SHADERY_USE_VERTEX_OFFSET 1
        float3 ShaderyVertexOffset(float3 positionOS, float3 normalOS)
        {
            float3 positionWS = TransformObjectToWorld(positionOS);
            float3 pivotWS = TransformObjectToWorld(float3(0.0, -0.5, 0.0));     // podstawa sześcianu
            float influence = ShaderyInfluence(pivotWS);

            // im wyżej nad podstawą, tym większe odgięcie (podstawa stoi w miejscu)
            float height = saturate(positionOS.y + 0.5);
            float2 away = pivotWS.xz - _Shadery_InteractorPos.xz;
            away = away / max(length(away), 0.001);

            positionWS.xz += away * influence * _BendStrength * height * height;
            positionWS.y -= influence * _BendStrength * 0.35 * height * height;
            return TransformWorldToObject(positionWS);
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half influence    : TEXCOORD2;
                half fogFactor    : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert (Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 positionOS = ShaderyVertexOffset(input.positionOS.xyz, input.normalOS);
                output.positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.influence = ShaderyInfluence(TransformObjectToWorld(float3(0.0, -0.5, 0.0)));
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = ShaderyMainLight(input.positionWS);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, _BaseColor.rgb, half3(0.3h, 0.3h, 0.3h), 32.0h, 0.3h);
                color += ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, _BaseColor.rgb, half3(0.3h, 0.3h, 0.3h), 32.0h, 0.3h);
                color += ShaderyAmbient(N, _BaseColor.rgb);
                color += _GlowColor.rgb * input.influence * input.influence;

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
