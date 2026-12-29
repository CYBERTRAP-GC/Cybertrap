// Proportion bar under the pictogram of a desk whose hosts are not all in the same state: a camera facing
// strip, one segment per state, the most severe on the left. The renderer user value holds the five
// lengths, six bits each (ShareCode).
Shader "Cybertrap/HostShareBar"
{
    Properties
    {
        _Palette ("Palette", 2D) = "white" {}
        _Size ("Width and height (meters)", Vector) = (0.9, 0.13, 0, 0)
        _Drop ("Distance under the pictogram anchor, on screen (meters)", Float) = 0.34
        _Border ("Border (meters)", Float) = 0.018
        _StateStep ("UV step between two state cells", Float) = 0.0625
        _HealthyUv ("Palette UV of the healthy cell", Vector) = (0, 0, 0, 0)
        _DarkUv ("Palette UV of the border color", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+11" }

        Pass
        {
            Name "HostShareBar"
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Palette);
            SAMPLER(sampler_Palette);

            CBUFFER_START(UnityPerMaterial)
                float4 _Size;
                float _Drop;
                float _Border;
                float _StateStep;
                float4 _HealthyUv;
                float4 _DarkUv;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                nointerpolation uint shares : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                float3 center = TransformWorldToView(TransformObjectToWorld(float3(0.0, 0.0, 0.0)));
                center.xy += input.positionOS.xy * _Size.xy + float2(0.0, -_Drop);
                output.positionCS = TransformWViewToHClip(center);
                output.uv = input.positionOS.xy + 0.5;
                output.shares = unity_RendererUserValue;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 border = _Border / _Size.xy;
                if (any(input.uv < border) || any(input.uv > 1.0 - border))
                {
                    return SAMPLE_TEXTURE2D(_Palette, sampler_Palette, _DarkUv.xy);
                }

                // HostState values from the most severe to the least: encrypted, infected, isolated, suspect.
                const uint order[5] = { 3, 2, 4, 1, 0 };
                float at = (input.uv.x - border.x) / (1.0 - 2.0 * border.x) * 63.0;
                float end = 0.0;
                uint state = 0;
                for (int i = 0; i < 5; i++)
                {
                    state = order[i];
                    end += (input.shares >> (state * 6)) & 63;
                    if (at < end)
                    {
                        break;
                    }
                }

                return SAMPLE_TEXTURE2D(_Palette, sampler_Palette, _HealthyUv.xy + float2(state * _StateStep, 0.0));
            }
            ENDHLSL
        }
    }
}
