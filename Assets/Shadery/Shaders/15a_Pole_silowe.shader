// ============================================================================
//  KROK 15a – tekstura głębi kamery: pole siłowe ze świecącym miejscem przecięcia.
//  URP (Depth Texture włączone w URP Asset) zapisuje głębię nieprzezroczystej sceny
//  w _CameraDepthTexture. Obiekt przezroczysty porównuje swoją odległość od kamery
//  z odległością sceny "za nim": mała różnica = dotyka innej powierzchni → świecenie.
//  To samo podejście: piana na brzegu wody, miękkie cząsteczki (soft particles), skanery.
// ============================================================================
Shader "Shadery/15a Pole siłowe (głębia sceny)"
{
    Properties
    {
        [HDR] _Color ("Kolor (HDR)", Color) = (0.3, 1.0, 2.0, 1)
        _IntersectWidth ("Szerokość przecięcia (m)", Range(0.01, 2)) = 0.4
        _RimPower ("Fresnel – potęga", Range(0.5, 8)) = 3
        _BaseAlpha ("Krycie powierzchni", Range(0, 1)) = 0.05
        _PatternScale ("Gęstość pasów", Range(0, 60)) = 20
        _PatternSpeed ("Prędkość pasów", Range(-3, 3)) = 0.5
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "ForceField"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Off             // widać też wewnętrzną stronę kuli

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // SampleSceneDepth(uv) – odczyt _CameraDepthTexture
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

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
                float eyeDepth    : TEXCOORD3;     // odległość piksela od kamery (wzdłuż osi widzenia)
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _IntersectWidth;
                half _RimPower;
                half _BaseAlpha;
                float _PatternScale;
                float _PatternSpeed;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.eyeDepth = -TransformWorldToView(output.positionWS).z;   // kamera patrzy wzdłuż −Z
                output.uv = input.uv;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                // (1) współrzędne piksela na ekranie 0…1 i głębia sceny w tym miejscu
                float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
                float sceneRawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(sceneRawDepth, _ZBufferParams);   // w metrach

                // (2) przecięcie: różnica odległości sceny i powierzchni pola
                float difference = sceneEyeDepth - input.eyeDepth;
                half intersect = 1.0h - saturate(difference / _IntersectWidth);

                // (3) Fresnel (abs – działa dla obu stron przy Cull Off)
                half3 N = normalize(input.normalWS);
                half3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half fresnel = pow(1.0h - saturate(abs(dot(N, V))), _RimPower);

                // (4) pasy przesuwające się po powierzchni
                half stripes = sin((input.uv.y * _PatternScale - _Time.y * _PatternSpeed) * TWO_PI) * 0.5 + 0.5;
                stripes = stripes * stripes * 0.25h;

                half alpha = saturate(_BaseAlpha + fresnel + intersect * intersect + stripes) * _Color.a;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
