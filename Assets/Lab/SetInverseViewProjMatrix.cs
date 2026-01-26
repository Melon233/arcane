using UnityEngine;

[ExecuteInEditMode]  // 编辑器中也能看到效果（可选，但对后处理调试很方便）
[RequireComponent(typeof(Camera))]
public class SetInverseViewProjMatrix : MonoBehaviour
{
    private Camera cam;

    // 你在 Shader Graph / Custom Function 中用的全局变量名
    private static readonly int InverseViewProjID = Shader.PropertyToID("_InverseViewProjection");

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void OnPreRender()          // 渲染前更新（最推荐的位置）
    // 或者用 LateUpdate() / Update() 也可以，但 OnPreRender 更精确
    {
        if (cam == null) return;

        // 计算逆视图投影矩阵 = (View * Projection)^-1 = Projection^-1 * View^-1
        // Unity 的 camera.projectionMatrix 是 Projection
        // camera.worldToCameraMatrix 是 View
        Matrix4x4 viewProj = cam.projectionMatrix * cam.worldToCameraMatrix;
        Matrix4x4 inverseViewProj = viewProj.inverse;

        // 传入全局 Shader 属性（所有 Shader 都能访问）
        Shader.SetGlobalMatrix(InverseViewProjID, inverseViewProj);
    }

    // private void Update()
    // {
    //     if (cam == null) return;

    //     // 计算逆视图投影矩阵 = (View * Projection)^-1 = Projection^-1 * View^-1
    //     // Unity 的 camera.projectionMatrix 是 Projection
    //     // camera.worldToCameraMatrix 是 View
    //     Matrix4x4 viewProj = cam.projectionMatrix * cam.worldToCameraMatrix;
    //     Matrix4x4 inverseViewProj = viewProj.inverse;

    //     // 传入全局 Shader 属性（所有 Shader 都能访问）
    //     Shader.SetGlobalMatrix(InverseViewProjID, inverseViewProj);
    // }
    // 如果你想支持多相机，可以在这里加判断：if (cam == Camera.main) 之类
}