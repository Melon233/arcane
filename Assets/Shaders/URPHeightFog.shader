Shader "URP/HeightFog"
{
    Properties
    {
        _FogColor ("雾颜色", Color) = (0.5, 0.6, 0.7, 1.0)
        _FogDensity ("雾密度", Range(0, 10)) = 1.0
        _FogStartHeight ("雾起始高度", Float) = 0.0
        _FogEndHeight ("雾结束高度", Float) = 10.0
        _FogFalloff ("雾衰减", Range(0.1, 10)) = 1.0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest LEqual
        Cull Off

        Pass
        {
            Name "HeightFogPass"
            
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _FogColor;
                float _FogDensity;
                float _FogStartHeight;
                float _FogEndHeight;
                float _FogFalloff;
            CBUFFER_END

            TEXTURE2D_X(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                
                // 计算视图方向
                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);
                float3 viewPos = GetCameraPositionWS();
                output.viewDir = worldPos - viewPos;
                
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                // 采样场景颜色
                float4 sceneColor = SAMPLE_TEXTURE2D_X(
                    _CameraOpaqueTexture,
                    sampler_CameraOpaqueTexture,
                    input.uv
                );

                // 采样深度
                float rawDepth = SampleSceneDepth(input.uv);
                
                // 重建世界坐标
                float3 worldPos = ComputeWorldSpacePosition(
                    input.uv,
                    rawDepth,
                    UNITY_MATRIX_I_VP
                );

                // 计算高度雾因子
                float height = worldPos.y;
                float heightRange = _FogEndHeight - _FogStartHeight;
                
                // 计算高度在雾范围内的归一化值
                float heightFactor = saturate((height - _FogStartHeight) / max(0.0001, heightRange));
                
                // 使用指数衰减计算雾强度
                float fogFactor = 1.0 - exp(-heightFactor * _FogDensity * _FogFalloff);
                
                // 应用雾颜色
                float3 finalColor = lerp(sceneColor.rgb, _FogColor.rgb, fogFactor * _FogColor.a);
                
                return float4(finalColor, sceneColor.a);
            }
            ENDHLSL
        }
    }
}
