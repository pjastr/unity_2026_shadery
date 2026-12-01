// ============================================================================
//  ShaderyPasses.hlsl – wspólne przebiegi pomocnicze dla shaderów z projektu:
//    • ShadowCaster  – obiekt rzuca cień (renderowanie do mapy cieni),
//    • DepthOnly     – obiekt trafia do tekstury głębi (_CameraDepthTexture),
//    • DepthNormals  – głębia + normalne (np. SSAO).
//
//  Shader dołączający ten plik musi wcześniej (w bloku HLSLINCLUDE):
//    • dołączyć Core.hlsl i zadeklarować CBUFFER UnityPerMaterial,
//    • opcjonalnie zdefiniować:
//        #define SHADERY_USE_VERTEX_OFFSET  + funkcję
//            float3 ShaderyVertexOffset(float3 positionOS, float3 normalOS)
//          (te same przesunięcia wierzchołków co w przebiegu głównym – inaczej
//           cień i głębia nie pasowałyby do obiektu),
//        #define SHADERY_USE_CLIP + funkcję
//            void ShaderyClip(float2 uv)
//          (wycinanie pikseli, np. rozpuszczanie – dziury także w cieniu).
// ============================================================================
#ifndef SHADERY_PASSES_INCLUDED
#define SHADERY_PASSES_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

// Ustawiane przez URP podczas renderowania mapy cieni (kierunek / pozycja światła).
float3 _LightDirection;
float3 _LightPosition;

struct ShaderyDepthAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float2 uv         : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct ShaderyDepthVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv         : TEXCOORD0;
    float3 normalWS   : TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

float3 ShaderyApplyVertexOffset(float3 positionOS, float3 normalOS)
{
#if defined(SHADERY_USE_VERTEX_OFFSET)
    return ShaderyVertexOffset(positionOS, normalOS);
#else
    return positionOS;
#endif
}

void ShaderyApplyClip(float2 uv)
{
#if defined(SHADERY_USE_CLIP)
    ShaderyClip(uv);
#endif
}

// ---------------------------------------------------------------- ShadowCaster
ShaderyDepthVaryings ShaderyShadowVert(ShaderyDepthAttributes input)
{
    ShaderyDepthVaryings output = (ShaderyDepthVaryings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);

    float3 positionOS = ShaderyApplyVertexOffset(input.positionOS.xyz, input.normalOS);
    float3 positionWS = TransformObjectToWorld(positionOS);
    float3 normalWS = TransformObjectToWorldNormal(input.normalOS);

#if _CASTING_PUNCTUAL_LIGHT_SHADOW
    float3 lightDirectionWS = normalize(_LightPosition - positionWS);   // Point / Spot
#else
    float3 lightDirectionWS = _LightDirection;                          // Directional
#endif

    // Bias (Depth + Normal) z ustawień światła – ochrona przed "shadow acne"
    output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
    output.positionCS = ApplyShadowClamping(output.positionCS);
    output.uv = input.uv;
    output.normalWS = normalWS;
    return output;
}

half4 ShaderyShadowFrag(ShaderyDepthVaryings input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);
    ShaderyApplyClip(input.uv);
    return 0;
}

// ------------------------------------------------------- DepthOnly / DepthNormals
ShaderyDepthVaryings ShaderyDepthVert(ShaderyDepthAttributes input)
{
    ShaderyDepthVaryings output = (ShaderyDepthVaryings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    float3 positionOS = ShaderyApplyVertexOffset(input.positionOS.xyz, input.normalOS);
    output.positionCS = TransformObjectToHClip(positionOS);
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.uv = input.uv;
    return output;
}

half ShaderyDepthFrag(ShaderyDepthVaryings input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    ShaderyApplyClip(input.uv);
    return input.positionCS.z;
}

half4 ShaderyDepthNormalsFrag(ShaderyDepthVaryings input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    ShaderyApplyClip(input.uv);
    return half4(NormalizeNormalPerPixel(input.normalWS), 0.0);
}

#endif // SHADERY_PASSES_INCLUDED
