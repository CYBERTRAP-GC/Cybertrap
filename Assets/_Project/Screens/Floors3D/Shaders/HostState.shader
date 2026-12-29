// Screens and floor tiles of a desk. The faces that carry the state are mapped on the healthy palette
// cell; the renderer user value (the HostState index) slides them to the cell of the state. Faces on any
// other cell keep their color (the accent line of the ARIA rack). One material for every desk, no
// MaterialPropertyBlock: SRP Batcher and GPU Resident Drawer keep working.
Shader "Cybertrap/HostState"
{
    Properties
    {
        _BaseMap ("Palette", 2D) = "white" {}
        _StateStep ("UV step between two state cells", Float) = 0.0625
        _HealthyU ("Palette U of the healthy cell", Float) = 0.46875
        _Opacity ("Opacity", Range(0, 1)) = 1
        [HideInInspector] _SrcBlend ("Source blend", Float) = 1
        [HideInInspector] _DstBlend ("Destination blend", Float) = 0
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        Pass
        {
            Name "HostState"
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float _StateStep;
                float _HealthyU;
                half _Opacity;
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
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float onHealthy = step(abs(input.uv.x - _HealthyU), 0.5 * _StateStep);
                output.uv = input.uv + float2(onHealthy * unity_RendererUserValue * _StateStep, 0.0);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                return half4(color.rgb, _Opacity);
            }
            ENDHLSL
        }
    }
}
