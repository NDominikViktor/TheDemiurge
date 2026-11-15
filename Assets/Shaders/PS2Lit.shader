Shader "TheDemiurge/PS2Lit"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Snap ("Vertex snap (grid steps)", Range(20, 300)) = 90
        _Ambient ("Ambient boost", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                float _Snap;
                float _Ambient;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 light : TEXCOORD1;
                half fogFactor : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs vp = GetVertexPositionInputs(input.positionOS.xyz);
                float4 clip = vp.positionCS;

                // PS2-style vertex snapping: the vertices jump to a coarse screen grid
                float2 ndc = clip.xy / clip.w;
                ndc = floor(ndc * _Snap + 0.5) / _Snap;
                clip.xy = ndc * clip.w;

                output.positionCS = clip;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);

                // Simple per-vertex lighting (main light + ambient)
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                Light mainLight = GetMainLight();
                half ndotl = saturate(dot(normalWS, mainLight.direction)) * 0.5h + 0.5h;
                half3 ambient = SampleSH(normalWS) * _Ambient;
                output.light = ambient + mainLight.color * ndotl;

                output.fogFactor = ComputeFogFactor(vp.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                half3 color = tex.rgb * input.light;
                color = MixFog(color, input.fogFactor);
                return half4(color, 1.0h);
            }
            ENDHLSL
        }
    }
}
