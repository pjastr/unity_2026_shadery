// ============================================================================
//  KROK 4 – własne oświetlenie: Lambert + Blinn-Phong + światło otoczenia.
//    kolor = albedo · światło · max(0, N·L)                 (rozproszenie – Lambert)
//          + kolorOdbłysku · światło · max(0, N·H)^n        (odbłysk – Blinn-Phong)
//          + albedo · ambient(N)                             (otoczenie – harmoniki sferyczne)
//  Tylko światło główne (słońce), bez odbierania cieni – to dodaje krok 5.
//  Przebiegi ShadowCaster i DepthOnly sprawiają, że obiekt RZUCA cień.
// ============================================================================
Shader "Shadery/04 Lambert i Blinn-Phong"
{
    Properties
    {
        [MainTexture] _BaseMap ("Tekstura (albedo)", 2D) = "white" {}
        [MainColor] _BaseColor ("Kolor (albedo)", Color) = (0.85, 0.3, 0.25, 1)
        _AmbientStrength ("Światło otoczenia (ambient)", Range(0, 1)) = 1
        _Wrap ("Zawinięcie światła (0 = Lambert, 1 = half-Lambert)", Range(0, 1)) = 0
        _SpecularColor ("Kolor odbłysku", Color) = (1, 1, 1, 1)
        _SpecStrength ("Siła odbłysku", Range(0, 2)) = 1
        _Shininess ("Połysk – wykładnik n", Range(1, 256)) = 32
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        // HLSLINCLUDE – kod wspólny dla WSZYSTKICH przebiegów (ten sam CBUFFER = SRP Batcher)
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _AmbientStrength;
            half _Wrap;
            half4 _SpecularColor;
            half _SpecStrength;
            half _Shininess;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // GetMainLight(), SampleSH() – oświetlenie URP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                half3 N = normalize(input.normalWS);                              // normalna
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);        // do kamery

                Light mainLight = GetMainLight();                                 // kierunek i kolor słońca
                half3 L = mainLight.direction;                                    // do światła

                // --- rozproszenie (Lambert, opcjonalnie "zawinięte") ---
                half NdotL = dot(N, L);
                half diffuse = saturate((NdotL + _Wrap) / (1.0h + _Wrap));

                // --- odbłysk (Blinn-Phong): wektor połówkowy H między L i V ---
                half3 H = SafeNormalize(L + V);
                half specular = pow(saturate(dot(N, H)), _Shininess) * _SpecStrength;
                specular *= step(0.0h, NdotL);                                    // brak odbłysku w cieniu własnym

                half3 direct = (albedo * diffuse + _SpecularColor.rgb * specular) * mainLight.color;

                // --- otoczenie: światło nieba z okna Lighting (harmoniki sferyczne) ---
                half3 ambient = SampleSH(N) * albedo * _AmbientStrength;

                return half4(direct + ambient, 1.0);
            }
            ENDHLSL
        }

        // Rzucanie cienia – wspólny kod z ShaderyPasses.hlsl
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
            #include "Assets/Shadery/Shaders/Include/ShaderyPasses.hlsl"
            ENDHLSL
        }

        // Głębia – potrzebna m.in. do tekstury głębi kamery (_CameraDepthTexture)
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex ShaderyDepthVert
            #pragma fragment ShaderyDepthFrag
            #include "Assets/Shadery/Shaders/Include/ShaderyPasses.hlsl"
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
