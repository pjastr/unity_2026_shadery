// ============================================================================
//  KROK 3 – "debugowanie" shadera: dane geometrii pokazane jako kolor.
//  Shader nie ma debuggera krok po kroku – najprostsza metoda to wypisać
//  wartość jako kolor piksela (wektor −1…1 przeskalowany do 0…1).
//    • normalna w przestrzeni obiektu (Object Space) – obraca się razem z obiektem,
//    • normalna w przestrzeni świata (World Space) – kolor zależy od kierunku w świecie,
//    • pozycja w świecie, kierunek do kamery, N·V (podstawa efektu Fresnela).
// ============================================================================
Shader "Shadery/03 Podgląd danych (debug)"
{
    Properties
    {
        [Enum(UV,0,Normal Object Space,1,Normal World Space,2,Position World Space,3,View Direction,4,N dot V,5)]
        _Mode ("Co pokazać", Float) = 0
        _PositionScale ("Skala pozycji (tryb 3)", Range(0.1, 4)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "Debug"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;        // normalna wierzchołka (z siatki)
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalOS   : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
            };

            CBUFFER_START(UnityPerMaterial)
                float _Mode;
                float _PositionScale;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);    // obiekt → świat
                output.positionCS = TransformWorldToHClip(output.positionWS);        // świat → clip
                output.normalOS = input.normalOS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);     // uwzględnia obrót i skalę
                output.uv = input.uv;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                // Po interpolacji długość normalnej < 1 – trzeba ją znormalizować
                float3 n = normalize(input.normalWS);
                float3 v = GetWorldSpaceNormalizeViewDir(input.positionWS);         // punkt → kamera

                float3 c;
                if (_Mode < 0.5)      c = float3(frac(input.uv), 0.0);
                else if (_Mode < 1.5) c = normalize(input.normalOS) * 0.5 + 0.5;
                else if (_Mode < 2.5) c = n * 0.5 + 0.5;
                else if (_Mode < 3.5) c = frac(input.positionWS * _PositionScale);
                else if (_Mode < 4.5) c = v * 0.5 + 0.5;
                else                  c = saturate(dot(n, v)).xxx;                  // 1 = patrzymy prostopadle

                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
