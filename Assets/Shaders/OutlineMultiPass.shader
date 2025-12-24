Shader "Custom/URP/OutlineMultiPass"
{
    Properties
    {
        // ===== 基础颜色 =====
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)

        // ===== 描边参数 =====
        _OutlineWidth ("Outline Width", Float) = 0.02
        _OutlineDarkFactor ("Outline Dark Factor", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
            "Queue"="Geometry"
        }

        // =========================================================
        // Pass 0：反面外壳描边（基于原色暗化）
        // =========================================================
        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode"="SRPDefaultUnlit" }

            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            float4 _BaseColor;

            float  _OutlineWidth;
            float  _OutlineDarkFactor;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;

                // 沿 Object Space 法线外扩
                float3 expandedPos =
                    v.positionOS.xyz + v.normalOS * _OutlineWidth;

                o.positionCS = TransformObjectToHClip(expandedPos);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);

                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                // 采样原始颜色
                half4 baseCol = tex2D(_BaseMap, i.uv) * _BaseColor;

                // 暗化作为描边颜色
                baseCol.rgb *= _OutlineDarkFactor;

                // 防止 HDR 过亮
                baseCol.rgb = saturate(baseCol.rgb);

                return baseCol;
            }
            ENDHLSL
        }

        // =========================================================
        // Pass 1：正常 Forward 渲染（Unlit 示例）
        // =========================================================
        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            float4 _BaseColor;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half4 col = tex2D(_BaseMap, i.uv);
                return col * _BaseColor;
            }
            ENDHLSL
        }
    }
}
