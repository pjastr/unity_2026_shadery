// ============================================================================
//  ShaderyGraphFunctions.hlsl – funkcje dla węzła Custom Function w Shader Graph (krok 23).
//  Węzeł: Type = File, Source = ten plik, Name = ShaderyFbm (albo ShaderyStripes).
//  Przyrostek _float / _half oznacza precyzję – Shader Graph sam wybiera właściwą wersję.
//  Parametry "out" to wyjścia węzła; kolejność i typy muszą odpowiadać Inputs/Outputs w Node Settings.
// ============================================================================
#ifndef SHADERY_GRAPH_FUNCTIONS_INCLUDED
#define SHADERY_GRAPH_FUNCTIONS_INCLUDED

float ShaderyGraphHash(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float ShaderyGraphValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = ShaderyGraphHash(i);
    float b = ShaderyGraphHash(i + float2(1, 0));
    float c = ShaderyGraphHash(i + float2(0, 1));
    float d = ShaderyGraphHash(i + float2(1, 1));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

// Szum fBm: 4 oktawy szumu wartości. Inputs: UV (Vector 2), Scale (Float). Output: Out (Float).
void ShaderyFbm_float(float2 UV, float Scale, out float Out)
{
    float2 p = UV * Scale;
    float sum = 0.0;
    float amp = 0.5;
    for (int o = 0; o < 4; o++)
    {
        sum += ShaderyGraphValueNoise(p) * amp;
        p *= 2.03;
        amp *= 0.5;
    }
    Out = sum / 0.9375;
}

void ShaderyFbm_half(half2 UV, half Scale, out half Out)
{
    float result;
    ShaderyFbm_float(UV, Scale, result);
    Out = (half)result;
}

// Paski z miękką krawędzią. Inputs: UV (Vector 2), Count (Float), Softness (Float). Output: Out (Float).
void ShaderyStripes_float(float2 UV, float Count, float Softness, out float Out)
{
    float s = sin(UV.x * Count * 6.28318530718) * 0.5 + 0.5;
    Out = smoothstep(0.5 - Softness, 0.5 + Softness, s);
}

void ShaderyStripes_half(half2 UV, half Count, half Softness, out half Out)
{
    float result;
    ShaderyStripes_float(UV, Count, Softness, result);
    Out = (half)result;
}

#endif // SHADERY_GRAPH_FUNCTIONS_INCLUDED
