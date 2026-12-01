// ============================================================================
//  KROK 10 – cieniowanie kreskówkowe (toon / cel shading) i kontur.
//  • Zamiast płynnego N·L – kilka progów jasności (kwantyzacja: floor),
//  • odbłysk i poświata krawędzi jako ostre plamy (smoothstep z wąskim zakresem),
//  • kontur metodą "odwróconej skorupy" (inverted hull): drugi przebieg rysuje
//    powiększony obiekt (wierzchołki przesunięte wzdłuż normalnej) tylko od środka (Cull Front).
//  Dwa przebiegi kolorowe w URP: UniversalForward + SRPDefaultUnlit (URP rysuje oba).
// ============================================================================
Shader "Shadery/10 Toon i kontur"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor oświetlony", Color) = (1, 0.55, 0.3, 1)
        _ShadowColor ("Kolor w cieniu", Color) = (0.45, 0.2, 0.25, 1)
        _Steps ("Liczba progów jasności", Range(1, 5)) = 2
        _StepSoftness ("Miękkość progu", Range(0.001, 0.2)) = 0.02
        _SpecSize ("Wielkość odbłysku", Range(0, 0.3)) = 0.04
        _SpecColor2 ("Kolor odbłysku", Color) = (1, 1, 1, 1)
        _RimSize ("Poświata krawędzi – próg", Range(0, 1)) = 0.7
        _RimColor ("Kolor poświaty", Color) = (1, 0.9, 0.8, 1)
        _OutlineWidth ("Grubość konturu (m)", Range(0, 0.1)) = 0.025
        _OutlineColor ("Kolor konturu", Color) = (0.08, 0.05, 0.1, 1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _ShadowColor;
            half _Steps;
            half _StepSoftness;
            half _SpecSize;
            half4 _SpecColor2;
            half _RimSize;
            half4 _RimColor;
            float _OutlineWidth;
            half4 _OutlineColor;
        CBUFFER_END
        ENDHLSL

        // ---------------------------------------------------------------- 1. obiekt
        Pass
        {
            Name "ToonForward"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Assets/Shadery/Shaders/Include/ShaderyLighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half fogFactor    : TEXCOORD2;
            };

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                Light mainLight = ShaderyMainLight(input.positionWS);

                // jasność 0…1 (z cieniem), potem progi
                half NdotL = dot(N, mainLight.direction);
                half light01 = saturate(NdotL) * mainLight.shadowAttenuation;
                half steps = max(1.0h, floor(_Steps));
                half scaled = light01 * steps;
                half band = floor(scaled);
                // miękkie przejście tylko w wąskim pasie wokół każdego progu
                half toon = (band + smoothstep(0.5h - _StepSoftness, 0.5h + _StepSoftness, scaled - band)) / steps;
                toon = saturate(toon);

                half3 color = lerp(_ShadowColor.rgb, _BaseColor.rgb, toon) * mainLight.color;

                // ostry odbłysk
                half3 H = SafeNormalize(mainLight.direction + V);
                half NdotH = saturate(dot(N, H));
                half spec = smoothstep(1.0h - _SpecSize - 0.005h, 1.0h - _SpecSize + 0.005h, NdotH) * step(0.01h, light01);
                color = lerp(color, _SpecColor2.rgb, spec * step(0.0001h, _SpecSize));

                // poświata krawędzi po oświetlonej stronie
                half rim = (1.0h - saturate(dot(N, V))) * saturate(NdotL);
                rim = smoothstep(_RimSize - 0.01h, _RimSize + 0.01h, rim);
                color = lerp(color, _RimColor.rgb, rim);

                // odrobina otoczenia, żeby cień nie był płaską czernią
                color += SampleSH(N) * _ShadowColor.rgb * 0.2h;

                color = MixFog(color, input.fogFactor);
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        // ---------------------------------------------------------------- 2. kontur
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front            // widać tylko "wnętrze" powiększonej skorupy → obwódka

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half fogFactor    : TEXCOORD0;
            };

            Varyings vert (Attributes input)
            {
                Varyings output;
                // przesunięcie wzdłuż normalnej w przestrzeni świata (grubość w metrach)
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                positionWS += normalWS * _OutlineWidth;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                return half4(MixFog(_OutlineColor.rgb, input.fogFactor), 1.0);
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
