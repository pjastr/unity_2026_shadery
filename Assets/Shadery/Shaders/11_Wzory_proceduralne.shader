// ============================================================================
//  KROK 11 – wzory proceduralne: obraz liczony z UV, bez żadnej tekstury.
//  Najważniejsze "klocki" matematyczne shaderów:
//    frac(x)            – część ułamkowa → powtarzanie (kafelki)
//    floor(x)           – numer kafelka
//    step(a, x)         – 0 lub 1 (ostra krawędź), smoothstep(a, b, x) – miękka krawędź
//    length(p)          – odległość od środka (koła), atan2(y, x) – kąt (wzory biegunowe)
//    sin(x + czas)      – fale i animacja, hash(p) – pseudolosowość (szum)
// ============================================================================
Shader "Shadery/11 Wzory proceduralne"
{
    Properties
    {
        [Enum(Paski,0,Szachownica,1,Kola,2,Spirala,3,Szum,4,Plazma,5)] _Pattern ("Wzór", Float) = 0
        _ColorA ("Kolor A", Color) = (0.1, 0.12, 0.2, 1)
        _ColorB ("Kolor B", Color) = (1, 0.75, 0.2, 1)
        _Scale ("Skala (liczba powtórzeń)", Range(1, 40)) = 8
        _Speed ("Prędkość animacji", Range(0, 5)) = 0.5
        _Softness ("Miękkość krawędzi", Range(0.001, 0.5)) = 0.02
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
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float _Pattern;
                half4 _ColorA;
                half4 _ColorB;
                float _Scale;
                float _Speed;
                float _Softness;
            CBUFFER_END

            // --- pseudolosowość i szum wartości (value noise) ---
            float ShaderyHash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ShaderyValueNoise(float2 p)
            {
                float2 i = floor(p);                 // narożnik komórki
                float2 f = frac(p);                  // pozycja w komórce
                float2 u = f * f * (3.0 - 2.0 * f);  // gładka interpolacja (smoothstep)
                float a = ShaderyHash21(i);
                float b = ShaderyHash21(i + float2(1, 0));
                float c = ShaderyHash21(i + float2(0, 1));
                float d = ShaderyHash21(i + float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            // fBm – suma kilku "oktaw" szumu o rosnącej częstotliwości
            float ShaderyFbm(float2 p)
            {
                float sum = 0.0;
                float amp = 0.5;
                for (int o = 0; o < 4; o++)
                {
                    sum += ShaderyValueNoise(p) * amp;
                    p *= 2.03;
                    amp *= 0.5;
                }
                return sum;
            }

            float ShaderySharpen(float x)
            {
                return smoothstep(0.5 - _Softness, 0.5 + _Softness, x);
            }

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float t = _Time.y * _Speed;
                float v;

                if (_Pattern < 0.5)          // paski
                {
                    v = ShaderySharpen(sin((uv.x * _Scale + t) * TWO_PI) * 0.5 + 0.5);
                }
                else if (_Pattern < 1.5)     // szachownica
                {
                    float2 cell = floor(uv * _Scale + float2(t, 0.0));
                    v = frac((cell.x + cell.y) * 0.5) * 2.0;
                }
                else if (_Pattern < 2.5)     // koła w kafelkach
                {
                    float2 p = frac(uv * _Scale) - 0.5;           // środek kafelka = (0, 0)
                    float radius = 0.3 + 0.1 * sin(t * 3.0);
                    v = 1.0 - smoothstep(radius - _Softness, radius + _Softness, length(p));
                }
                else if (_Pattern < 3.5)     // spirala (współrzędne biegunowe)
                {
                    float2 p = uv - 0.5;
                    float angle = atan2(p.y, p.x) / TWO_PI + 0.5;  // 0…1
                    float dist = length(p);
                    v = ShaderySharpen(sin((angle * 3.0 + dist * _Scale - t) * TWO_PI) * 0.5 + 0.5);
                }
                else if (_Pattern < 4.5)     // szum fBm
                {
                    v = ShaderyFbm(uv * _Scale + float2(t, t * 0.3));
                }
                else                         // plazma – suma sinusów
                {
                    float2 p = uv * _Scale;
                    v = sin(p.x + t) + sin(p.y * 0.7 + t * 1.3) + sin((p.x + p.y) * 0.5 + t * 0.7)
                      + sin(length(uv - 0.5) * _Scale * 1.5 - t * 2.0);
                    v = v * 0.125 + 0.5;
                }

                return half4(lerp(_ColorA.rgb, _ColorB.rgb, saturate(v)), 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
