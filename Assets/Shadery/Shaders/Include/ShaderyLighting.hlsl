// ============================================================================
//  ShaderyLighting.hlsl – własny model oświetlenia Blinna-Phonga dla URP.
//  To ten sam wzór, który w kroku 4 jest zapisany bezpośrednio w shaderze;
//  tu przeniesiony do funkcji, żeby kolejne shadery były krótsze.
//
//  Wymagane słowa kluczowe w przebiegu UniversalForward (patrz 05_Oswietlenie):
//    _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE – cienie słońca,
//    _ADDITIONAL_LIGHTS, _CLUSTER_LIGHT_LOOP (Forward+) – dodatkowe światła,
//    _ADDITIONAL_LIGHT_SHADOWS, _SHADOWS_SOFT…       – cienie świateł dodatkowych.
// ============================================================================
#ifndef SHADERY_LIGHTING_INCLUDED
#define SHADERY_LIGHTING_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Jedno światło: rozproszenie (Lambert z "zawinięciem") + odbłysk (Blinn-Phong).
//   wrap = 0 – klasyczny Lambert, wrap = 1 – światło "owija" bryłę (half-Lambert)
half3 ShaderyBlinnPhong(Light light, half3 normalWS, half3 viewDirWS,
                        half3 albedo, half3 specColor, half shininess, half wrap)
{
    half NdotL = dot(normalWS, light.direction);
    half diffuseTerm = saturate((NdotL + wrap) / (1.0h + wrap));

    half3 halfDir = SafeNormalize(light.direction + viewDirWS);           // wektor połówkowy H
    half specTerm = pow(saturate(dot(normalWS, halfDir)), shininess);
    specTerm *= step(0.0h, NdotL);                                        // brak odbłysku po ciemnej stronie

    half3 radiance = light.color * (light.distanceAttenuation * light.shadowAttenuation);
    return (albedo * diffuseTerm + specColor * specTerm) * radiance;
}

// Światło główne (słońce) z cieniem.
Light ShaderyMainLight(float3 positionWS)
{
    float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
    return GetMainLight(shadowCoord);
}

// Suma świateł dodatkowych (Point, Spot) – działa w ścieżce Forward i Forward+.
half3 ShaderyAdditionalLights(float3 positionWS, float4 positionCS, half3 normalWS, half3 viewDirWS,
                              half3 albedo, half3 specColor, half shininess, half wrap)
{
    half3 color = 0;
#if defined(_ADDITIONAL_LIGHTS)
    // LIGHT_LOOP_BEGIN w Forward+ korzysta ze zmiennej o nazwie inputData
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    uint pixelLightCount = GetAdditionalLightsCount();

    #if USE_CLUSTER_LIGHT_LOOP
    // Forward+: dodatkowe światła kierunkowe są poza klastrami
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
    {
        Light light = GetAdditionalLight(lightIndex, positionWS, half4(1, 1, 1, 1));
        color += ShaderyBlinnPhong(light, normalWS, viewDirWS, albedo, specColor, shininess, wrap);
    }
    #endif

    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light light = GetAdditionalLight(lightIndex, positionWS, half4(1, 1, 1, 1));
        color += ShaderyBlinnPhong(light, normalWS, viewDirWS, albedo, specColor, shininess, wrap);
    LIGHT_LOOP_END
#endif
    return color;
}

// Światło otoczenia (ambient) z harmonik sferycznych – niebo / gradient z okna Lighting.
half3 ShaderyAmbient(half3 normalWS, half3 albedo)
{
    return SampleSH(normalWS) * albedo;
}

#endif // SHADERY_LIGHTING_INCLUDED
