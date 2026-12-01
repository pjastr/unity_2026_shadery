// ============================================================================
//  KROK 7 – animacja wierzchołków w vertex shaderze.
//  Tryb 0 – fala na płaszczyźnie:  y += A · sin(k · (pozycja · kierunek) + czas · prędkość)
//  Tryb 1 – pulsowanie wzdłuż normalnej (oddychająca kula, galareta).
//  Geometria zmienia się TYLKO na GPU (siatka w pamięci zostaje bez zmian, collider też).
//  Ta sama funkcja przesunięcia działa w przebiegach ShadowCaster i DepthOnly –
//  inaczej cień pokazywałby płaską siatkę (SHADERY_USE_VERTEX_OFFSET).
//  Animacja w oknie Scene bez trybu Play: włącz "Always Refresh" (menu efektów nad widokiem).
// ============================================================================
Shader "Shadery/07 Animacja wierzchołków (fala)"
{
    Properties
    {
        [Enum(Fala na plaszczyznie,0,Pulsowanie wzdluz normalnej,1)] _Mode ("Tryb", Float) = 0
        _ColorLow ("Kolor doliny", Color) = (0.05, 0.25, 0.5, 1)
        _ColorHigh ("Kolor grzbietu", Color) = (0.5, 0.9, 1, 1)
        _Amplitude ("Amplituda A", Range(0, 1)) = 0.3
        _Frequency ("Częstotliwość k", Range(0, 10)) = 2
        _Speed ("Prędkość", Range(0, 10)) = 2
        _Direction ("Kierunek fali (x, z)", Vector) = (1, 0, 0.4, 0)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _Mode;
            half4 _ColorLow;
            half4 _ColorHigh;
            float _Amplitude;
            float _Frequency;
            float _Speed;
            float4 _Direction;
        CBUFFER_END

        // Wspólne dla wszystkich przebiegów: przesunięcie wierzchołka (Object Space)
        #define SHADERY_USE_VERTEX_OFFSET 1

        float ShaderyWavePhase(float3 positionOS)
        {
            float2 dir = normalize(_Direction.xz + float2(1e-5, 0.0));
            return dot(positionOS.xz, dir) * _Frequency + _Time.y * _Speed;
        }

        float3 ShaderyVertexOffset(float3 positionOS, float3 normalOS)
        {
            if (_Mode < 0.5)
            {
                positionOS.y += sin(ShaderyWavePhase(positionOS)) * _Amplitude;
            }
            else
            {
                float pulse = sin(positionOS.y * _Frequency * 3.0 + _Time.y * _Speed) * 0.5 + 0.5;
                positionOS += normalOS * pulse * _Amplitude;
            }
            return positionOS;
        }

        // Nowa normalna fali: pochodna sinusa → nachylenie powierzchni
        float3 ShaderyWaveNormal(float3 positionOS, float3 normalOS)
        {
            if (_Mode >= 0.5)
                return normalOS;
            float2 dir = normalize(_Direction.xz + float2(1e-5, 0.0));
            float slope = cos(ShaderyWavePhase(positionOS)) * _Amplitude * _Frequency;   // dy/ds
            return normalize(float3(-dir.x * slope, 1.0, -dir.y * slope));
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
                half height01     : TEXCOORD2;     // 0 = dolina, 1 = grzbiet
                half fogFactor    : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert (Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 displaced = ShaderyVertexOffset(input.positionOS.xyz, input.normalOS);
                float3 normalOS = ShaderyWaveNormal(input.positionOS.xyz, input.normalOS);

                output.positionWS = TransformObjectToWorld(displaced);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(normalOS);
                float offset = length(displaced - input.positionOS.xyz) * sign(dot(displaced - input.positionOS.xyz, normalOS) + 1e-5);
                output.height01 = saturate(offset / max(_Amplitude, 1e-3) * 0.5 + 0.5);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input, FRONT_FACE_TYPE isFrontFace : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half3 N = normalize(input.normalWS);
                N = IS_FRONT_VFACE(isFrontFace, N, -N);                      // Cull Off: tylna strona ma odwróconą normalną
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half3 albedo = lerp(_ColorLow.rgb, _ColorHigh.rgb, input.height01);

                Light mainLight = ShaderyMainLight(input.positionWS);
                half3 color = ShaderyBlinnPhong(mainLight, N, V, albedo, half3(0.6h, 0.6h, 0.6h), 64.0h, 0.2h);
                color += ShaderyAdditionalLights(input.positionWS, input.positionCS, N, V, albedo, half3(0.6h, 0.6h, 0.6h), 64.0h, 0.2h);
                color += ShaderyAmbient(N, albedo);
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
