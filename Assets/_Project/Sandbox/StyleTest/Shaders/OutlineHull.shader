// Inverted hull outline for the style test floor (T029, track B).
// Drawn as a second material on a mesh: back faces of the same box, grown by a constant width in world
// space. Made for axis-aligned boxes (blockout): every corner moves along its own diagonal.
// A real model needs smoothed normals baked into the mesh instead, which is part of the cost of track B.
Shader "Cybertrap/OutlineHull"
{
    Properties
    {
        _OutlineColor ("Outline color", Color) = (0, 0, 0, 1)
        _OutlineWidth ("Outline width (meters)", Float) = 0.04
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+1" }

        Pass
        {
            Name "OutlineHull"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                positionWS += sign(input.positionOS.xyz) * _OutlineWidth;
                output.positionCS = TransformWorldToHClip(positionWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}
