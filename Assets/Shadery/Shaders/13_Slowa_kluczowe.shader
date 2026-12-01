// ============================================================================
//  KROK 13 – słowa kluczowe (keywords) i warianty shadera.
//  Jeden plik → wiele skompilowanych wersji (wariantów). Kod w #if … #endif
//  trafia tylko do wariantów z włączonym słowem kluczowym – zero kosztu, gdy wyłączone.
//    #pragma shader_feature_local …  – warianty tylko dla słów użytych w materiałach
//                                     (nieużyte są pomijane w buildzie!),
//    #pragma multi_compile …          – zawsze wszystkie warianty (np. słowa URP: cienie, mgła).
//  [Toggle(SŁOWO)] i [KeywordEnum(A, B, C)] w Properties – Inspektor sam włącza słowa.
//  Liczba wariantów rośnie wykładniczo: 2 × 2 × 3 = 12 dla tego shadera.
// ============================================================================
Shader "Shadery/13 Słowa kluczowe i warianty"
{
    Properties
    {
        [Toggle(_USE_TEXTURE)] _UseTexture ("Użyj tekstury (_USE_TEXTURE)", Float) = 0
        [MainTexture] _BaseMap ("Tekstura", 2D) = "white" {}
        [MainColor] _BaseColor ("Kolor", Color) = (0.35, 0.7, 0.95, 1)
        [KeywordEnum(Flat, Lambert, Toon)] _Shading ("Cieniowanie (_SHADING_…)", Float) = 1
        [Toggle(_USE_RIM)] _UseRim ("Poświata krawędzi (_USE_RIM)", Float) = 0
        [HDR] _RimColor ("Kolor poświaty", Color) = (1.5, 0.8, 0.3, 1)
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
            half4 _RimColor;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // --- słowa kluczowe materiału (local = nie zajmują globalnej puli słów) ---
            #pragma shader_feature_local_fragment _USE_TEXTURE
            #pragma shader_feature_local_fragment _USE_RIM
            #pragma shader_feature_local_fragment _SHADING_FLAT _SHADING_LAMBERT _SHADING_TOON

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
                half3 albedo = _BaseColor.rgb;
            #if defined(_USE_TEXTURE)
                albedo *= SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb;
            #endif

                half3 N = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                half NdotL = saturate(dot(N, mainLight.direction));

            #if defined(_SHADING_FLAT)
                half3 color = albedo;                                            // bez światła
            #elif defined(_SHADING_TOON)
                half3 color = albedo * (NdotL > 0.5h ? 1.0h : 0.45h) * mainLight.color;
            #else // _SHADING_LAMBERT
                half3 color = albedo * NdotL * mainLight.color + SampleSH(N) * albedo;
            #endif

            #if defined(_USE_RIM)
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                color += _RimColor.rgb * pow(1.0h - saturate(dot(N, V)), 3.0h);
            #endif

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
