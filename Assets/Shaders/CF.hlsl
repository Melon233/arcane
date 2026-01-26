void ReconstructWorldPosition_float(float4 screenPos, float sceneDepth, float4x4 viewProjInverse, out float3 worldPos)
{
    // 屏幕空间坐标 -> NDC
    float2 ndc = screenPos.xy / screenPos.w;
    ndc = ndc * 2.0 - 1.0;
    
    // 构造裁剪空间位置
    float4 clipPos = float4(ndc.x, ndc.y, sceneDepth * 2.0 - 1.0, 1.0);
    
    // 反投影到世界空间
    float4 world = mul(viewProjInverse, clipPos);
    worldPos = world.xyz / world.w;
}