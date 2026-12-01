// ============================================================================
//  KROK 2 – tekstura i współrzędne UV.
//  • UV (texcoord) to współrzędne 2D zapisane w wierzchołkach siatki: (0,0) – róg tekstury, (1,1) – róg przeciwny,
//  • Tiling / Offset z Inspektora trafiają do wektora _BaseMap_ST (xy = skala, zw = przesunięcie),
//  • _Time.y – czas w sekundach: przesuwanie UV w czasie = animowana tekstura.
// ============================================================================
Shader "Shadery/02 Tekstura i UV"
{
    Properties
    {
        [MainTexture] _BaseMap ("Tekstura", 2D) = "white" {}
        [MainColor] _BaseColor ("Kolor (mnożnik)", Color) = (1, 1, 1, 1)
        _ScrollSpeed ("Przesuwanie UV (x, y na sekundę)", Vector) = (0, 0, 0, 0)
        _UVDebug ("Pokaż UV jako kolor (0 = tekstura, 1 = UV)", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;     // pierwszy kanał UV siatki
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;     // UV po Tiling/Offset i przesuwaniu
            };

            // Tekstura i sampler są POZA buforem materiału
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;     // Tiling (xy) i Offset (zw) tekstury _BaseMap
                half4 _BaseColor;
                float4 _ScrollSpeed;
                half _UVDebug;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                // TRANSFORM_TEX(uv, _BaseMap) = uv * _BaseMap_ST.xy + _BaseMap_ST.zw
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap) + _ScrollSpeed.xy * _Time.y;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                // UV jako kolor: U → czerwony, V → zielony; frac = powtarzanie przy Tiling > 1
                half4 uvColor = half4(frac(input.uv), 0.0, 1.0);
                return lerp(texColor, uvColor, _UVDebug);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
