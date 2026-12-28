// Inverted hull outline with a width fixed on screen (sheet A-25). Drawn by a second renderer that shares the
// mesh of the object. The mesh carries the smoothed direction and its miter in the tangents (SmoothNormals).
// Vertices whose red color is off are dropped: small details have no outline.
Shader "Cybertrap/Outline"
{
    Properties
    {
        _Color ("Color", Color) = (0.047, 0.071, 0.094, 1)
        _CrisisColor ("Color during the crisis", Color) = (0.086, 0.051, 0.063, 1)
        _Width ("Width (pixels at 1080p)", Float) = 1.6
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry+1" }

        Pass
        {
            Name "Outline"
            Cull Front

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _CrisisColor;
                float _Width;
            CBUFFER_END

            float _OutlineCrisis01; // global, set with the crisis light

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 smoothed : TANGENT;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                if (input.color.r < 0.5h)
                {
                    return output; // the three corners land on one point: the triangle covers no pixel
                }

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float3 normalVS = TransformWorldToViewDir(TransformObjectToWorldNormal(input.smoothed.xyz));
                float2 direction = mul((float3x3)UNITY_MATRIX_P, normalVS).xy * _ScreenParams.xy;
                float squared = dot(direction, direction);
                if (squared > 1e-8)
                {
                    float pixels = _Width * input.smoothed.w * _ScreenParams.y / 1080.0;
                    output.positionCS.xy += direction * rsqrt(squared) * pixels * 2.0 / _ScreenParams.xy
                                            * output.positionCS.w;
                }

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return lerp(_Color, _CrisisColor, _OutlineCrisis01);
            }
            ENDHLSL
        }
    }
}
