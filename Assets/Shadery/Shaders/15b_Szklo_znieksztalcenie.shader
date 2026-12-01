// ============================================================================
//  KROK 15b – obraz sceny (_CameraOpaqueTexture): szkło, żar, woda.
//  URP (Opaque Texture włączone w URP Asset) kopiuje obraz nieprzezroczystej sceny
//  po jej narysowaniu. Obiekt przezroczysty czyta ten obraz z PRZESUNIĘTYMI
//  współrzędnymi ekranu → tło wygląda na załamane przez szkło lub falujące powietrze.
//  Ograniczenie: inne obiekty przezroczyste nie są widoczne "przez" to szkło.
// ============================================================================
Shader "Shadery/15b Szkło – zniekształcenie obrazu"
{
    Properties
    {
        _Tint ("Zabarwienie", Color) = (0.85, 0.95, 1, 1)
        [Normal][NoScaleOffset] _BumpMap ("Mapa normalnych (fale)", 2D) = "bump" {}
        _BumpTiling ("Gęstość fal", Range(0.1, 10)) = 2
        _ScrollSpeed ("Ruch fal (x, y)", Vector) = (0.05, 0.08, 0, 0)
        _Distortion ("Siła zniekształcenia", Range(0, 0.15)) = 0.03
        [HDR] _RimColor ("Odblask krawędzi (HDR)", Color) = (0.6, 0.8, 1.0, 1)
        _RimPower ("Fresnel – potęga", Range(0.5, 8)) = 4
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "Glass"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // SampleSceneColor(uv) – odczyt _CameraOpaqueTexture
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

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

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _BumpTiling;
                float4 _ScrollSpeed;
                float _Distortion;
                half4 _RimColor;
                half _RimPower;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                // (1) dwie warstwy fal przesuwane w przeciwnych kierunkach
                float2 uv1 = input.uv * _BumpTiling + _ScrollSpeed.xy * _Time.y;
                float2 uv2 = input.uv * _BumpTiling * 1.37 - _ScrollSpeed.yx * _Time.y;
                half3 n1 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv1));
                half3 n2 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv2));
                float2 offset = (n1.xy + n2.xy) * _Distortion;

                // (2) obraz sceny z przesuniętych współrzędnych ekranu
                float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
                half3 sceneColor = SampleSceneColor(screenUV + offset);

                // (3) zabarwienie i odblask na krawędziach
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half fresnel = pow(1.0h - saturate(dot(N, V)), _RimPower);

                half3 color = sceneColor * _Tint.rgb + _RimColor.rgb * fresnel;
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
