// Pictogram badge above a desk: a camera facing disc in the state color with its icon, so a
// state is never told by color alone. The renderer user value picks both the atlas cell and the color.
Shader "Cybertrap/HostStateBadge"
{
    Properties
    {
        _Pictograms ("Pictogram masks (red glyph, alpha disc)", 2D) = "black" {}
        _Palette ("Palette", 2D) = "white" {}
        _Diameter ("Diameter (meters)", Float) = 0.48
        _StateCount ("Number of cells in the atlas", Float) = 5
        _StateStep ("UV step between two state cells", Float) = 0.0625
        _HealthyUv ("Palette UV of the healthy cell", Vector) = (0, 0, 0, 0)
        _DarkUv ("Palette UV of the dark glyph color", Vector) = (0, 0, 0, 0)
        _LightUv ("Palette UV of the light glyph color", Vector) = (0, 0, 0, 0)
        _LightGlyphMask ("States with a light glyph (bit per state)", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+10" }

        Pass
        {
            Name "HostStateBadge"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Pictograms);
            SAMPLER(sampler_Pictograms);
            TEXTURE2D(_Palette);
            SAMPLER(sampler_Palette);

            CBUFFER_START(UnityPerMaterial)
                float _Diameter;
                float _StateCount;
                float _StateStep;
                float4 _HealthyUv;
                float4 _DarkUv;
                float4 _LightUv;
                float _LightGlyphMask;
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
                float2 maskUv : TEXCOORD0;
                float2 discUv : TEXCOORD1;
                float2 glyphUv : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                uint state = unity_RendererUserValue;
                float3 center = TransformWorldToView(TransformObjectToWorld(float3(0.0, 0.0, 0.0)));
                center.xy += input.positionOS.xy * _Diameter;
                output.positionCS = TransformWViewToHClip(center);
                output.maskUv = float2((input.uv.x + state) / _StateCount, input.uv.y);
                output.discUv = _HealthyUv.xy + float2(state * _StateStep, 0.0);
                output.glyphUv = (((uint)_LightGlyphMask >> state) & 1u) ? _LightUv.xy : _DarkUv.xy;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 mask = SAMPLE_TEXTURE2D(_Pictograms, sampler_Pictograms, input.maskUv);
                half3 disc = SAMPLE_TEXTURE2D(_Palette, sampler_Palette, input.discUv).rgb;
                half3 glyph = SAMPLE_TEXTURE2D(_Palette, sampler_Palette, input.glyphUv).rgb;
                return half4(lerp(disc, glyph, mask.r), mask.a);
            }
            ENDHLSL
        }
    }
}
