// ============================================================================
//  KROK 8b – hologram: przezroczystość addytywna + Fresnel + linie skanowania + migotanie.
//  Łączy poprzednie kroki: Fresnel (krok 6), pozycja w świecie (krok 3), _Time (krok 2),
//  mieszanie Blend SrcAlpha One (krok 8).
// ============================================================================
Shader "Shadery/08b Hologram"
{
    Properties
    {
        [HDR] _HoloColor ("Kolor (HDR)", Color) = (0.2, 1.2, 2.0, 1)
        _RimPower ("Fresnel – potęga", Range(0.5, 8)) = 2
        _BaseAlpha ("Krycie wnętrza", Range(0, 1)) = 0.1
        _LineDensity ("Gęstość linii (na metr)", Range(1, 100)) = 25
        _LineSpeed ("Prędkość linii", Range(-5, 5)) = 1
        _LineStrength ("Siła linii", Range(0, 1)) = 0.6
        _Flicker ("Migotanie", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "Hologram"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One      // addytywnie: hologram tylko rozjaśnia tło
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _HoloColor;
                half _RimPower;
                half _BaseAlpha;
                float _LineDensity;
                float _LineSpeed;
                half _LineStrength;
                half _Flicker;
            CBUFFER_END

            // pseudolosowa liczba 0…1 z liczby (ten sam argument → ten sam wynik)
            float ShaderyHash11(float x)
            {
                return frac(sin(x * 12.9898) * 43758.5453);
            }

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half fresnel = pow(1.0h - saturate(dot(N, V)), _RimPower);

                // poziome linie przesuwające się w górę (pozycja Y w świecie)
                float lines = sin((input.positionWS.y * _LineDensity - _Time.y * _LineSpeed * 5.0) * TWO_PI) * 0.5 + 0.5;
                half scan = lerp(1.0h, (half)lines, _LineStrength);

                // migotanie: co 1/20 s losowo przygaszony
                half flicker = 1.0h - _Flicker * step(0.85, ShaderyHash11(floor(_Time.y * 20.0)));

                half alpha = saturate(_BaseAlpha + fresnel) * scan * flicker;
                return half4(_HoloColor.rgb, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
