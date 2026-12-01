// ============================================================================
//  KROK 14a – bufor szablonu (stencil): MASKA ("okno portalu").
//  Bufor stencil to dodatkowa liczba 0–255 dla każdego piksela ekranu.
//  Ten shader niczego nie rysuje (ColorMask 0, ZWrite Off), tylko WPISUJE wartość Ref
//  w piksele zajęte przez obiekt (Comp Always, Pass Replace).
//  Kolejka Geometry-10 → maska jest rysowana przed obiektami, które ją sprawdzają.
// ============================================================================
Shader "Shadery/14a Stencil – maska (okno)"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Ref (wpisywana wartość)", Range(0, 255)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry-10" }

        Pass
        {
            Name "StencilMask"
            Tags { "LightMode" = "UniversalForward" }

            ColorMask 0         // nie zmieniaj koloru
            ZWrite Off          // nie zasłaniaj niczego w buforze głębi
            Cull Back           // okno działa tylko od strony przodu

            Stencil
            {
                Ref [_StencilRef]
                Comp Always     // test zawsze zaliczony…
                Pass Replace    // …i wpisz Ref do bufora stencil
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _StencilRef;
            CBUFFER_END

            float4 vert (float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half4 frag () : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
