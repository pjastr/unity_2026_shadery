// ============================================================================
//  KROK 1 – najprostszy shader URP: jednolity kolor, bez oświetlenia (Unlit).
//  Budowa pliku .shader:
//    Shader "ścieżka w menu"  →  Properties  →  SubShader (Tags)  →  Pass  →  HLSL
// ============================================================================
Shader "Shadery/01 Kolor (Unlit)"
{
    // (1) Properties – pola widoczne w Inspektorze materiału.
    //     Składnia: _Nazwa ("Etykieta", Typ) = wartość domyślna
    Properties
    {
        [MainColor] _BaseColor ("Kolor", Color) = (1, 0.55, 0.2, 1)
        _Intensity ("Jasność", Range(0, 3)) = 1
    }

    SubShader
    {
        // (2) Tagi: shader dla URP, obiekt nieprzezroczysty, kolejka Geometry (2000)
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "Unlit"
            // LightMode = UniversalForward – główny przebieg rysowania obiektu w URP
            Tags { "LightMode" = "UniversalForward" }

            // (3) Program HLSL: funkcja wierzchołków (vert) i pikseli (frag)
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Biblioteka URP: macierze, TransformObjectToHClip, makra CBUFFER…
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // (4) Dane wejściowe wierzchołka – z siatki (mesh)
            struct Attributes
            {
                float4 positionOS : POSITION;      // pozycja w przestrzeni obiektu (Object Space)
            };

            // (5) Dane przekazywane z vert do frag (interpolowane po trójkącie)
            struct Varyings
            {
                float4 positionCS : SV_POSITION;   // pozycja w przestrzeni przycięcia (Clip Space)
            };

            // (6) Zmienne materiału – nazwy jak w Properties.
            //     CBUFFER UnityPerMaterial = zgodność z SRP Batcherem
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Intensity;
            CBUFFER_END

            // (7) Vertex shader – wywoływany dla każdego wierzchołka
            Varyings vert (Attributes input)
            {
                Varyings output;
                // obiekt → świat → kamera → clip space (Model-View-Projection)
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            // (8) Fragment (pixel) shader – wywoływany dla każdego piksela obiektu
            half4 frag (Varyings input) : SV_Target
            {
                return half4(_BaseColor.rgb * _Intensity, 1.0);
            }
            ENDHLSL
        }
    }

    // Gdy żaden SubShader nie działa na danym sprzęcie – różowy shader błędu URP
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
