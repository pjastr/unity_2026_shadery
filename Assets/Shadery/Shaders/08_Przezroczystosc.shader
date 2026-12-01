// ============================================================================
//  KROK 8 – przezroczystość i mieszanie kolorów (blending).
//  Kolor piksela łączy się z tym, co już jest w buforze ekranu:
//      wynik = kolorShadera · Src  +  kolorEkranu · Dst
//    • Alpha Blend:  Blend SrcAlpha OneMinusSrcAlpha   (szkło, dym, UI)
//    • Additive:     Blend SrcAlpha One                (ogień, światło, hologram – tylko rozjaśnia)
//    • Multiply:     Blend DstColor Zero               (przyciemnianie, cienie-naklejki)
//  Obiekty przezroczyste: kolejka Transparent (3000), rysowane od najdalszych,
//  zwykle ZWrite Off (nie zasłaniają się w buforze głębi).
//  Wszystkie stany (Blend, ZWrite, Cull, ZTest) są tu właściwościami materiału.
// ============================================================================
Shader "Shadery/08 Przezroczystość i mieszanie"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor (A = krycie)", Color) = (0.2, 0.6, 1, 0.5)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Blend – Src (mnożnik koloru shadera)", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Blend – Dst (mnożnik koloru ekranu)", Float) = 10
        [Enum(Off,0,On,1)] _ZWrite ("ZWrite (zapis głębi)", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (które ścianki pominąć)", Float) = 2
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (test głębi)", Float) = 4
        _Shading ("Cieniowanie bryły (0–1)", Range(0, 1)) = 0.4
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "Transparent"
            Tags { "LightMode" = "UniversalForward" }

            // Stany renderowania sterowane z materiału: [_NazwaWłaściwości]
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]
            ZTest [_ZTest]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Shading;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                // lekkie cieniowanie, żeby było widać kształt bryły
                half NdotL = dot(normalize(input.normalWS), GetMainLight().direction) * 0.5h + 0.5h;
                half3 color = _BaseColor.rgb * lerp(1.0h, NdotL, _Shading);
                return half4(color, _BaseColor.a);     // alfa trafia do równania mieszania (SrcAlpha…)
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
