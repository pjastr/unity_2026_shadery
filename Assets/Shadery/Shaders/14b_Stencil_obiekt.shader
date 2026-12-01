// ============================================================================
//  KROK 14b – bufor szablonu (stencil): OBIEKT widoczny tylko "przez okno".
//  Piksel jest rysowany tylko wtedy, gdy wartość w buforze stencil spełnia test
//  względem Ref (domyślnie Equal: stencil == Ref). Ref 1…4 = cztery różne "światy"
//  w jednym pudełku – każdy widoczny tylko przez swoją ściankę.
//  Comp NotEqual – odwrotnie: obiekt znika w oknie (np. dziura w ścianie).
// ============================================================================
Shader "Shadery/14b Stencil – obiekt za oknem"
{
    Properties
    {
        [MainColor] _BaseColor ("Kolor", Color) = (1, 0.6, 0.2, 1)
        [IntRange] _StencilRef ("Stencil Ref (porównywana wartość)", Range(0, 255)) = 1
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comp", Float) = 3
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (Front = wnętrze pokoju)", Float) = 2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "StencilObject"
            Tags { "LightMode" = "UniversalForward" }
            Cull [_Cull]

            Stencil
            {
                Ref [_StencilRef]
                Comp [_StencilComp]   // 3 = Equal
            }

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
                float _StencilRef;
                float _StencilComp;
            CBUFFER_END

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag (Varyings input, FRONT_FACE_TYPE isFrontFace : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 N = normalize(input.normalWS);
                N = IS_FRONT_VFACE(isFrontFace, N, -N);      // ściany pokoju oglądane od środka
                Light mainLight = GetMainLight();
                half3 color = _BaseColor.rgb * (saturate(dot(N, mainLight.direction)) * mainLight.color + SampleSH(N));
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
