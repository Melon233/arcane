using UnityEngine;
using UnityEditor;
using System.Diagnostics;
using System.IO;
using System.Text;

public class BatRunnerTool : EditorWindow
{
    [MenuItem("Tools/生成 Protobuf")]
    public static void ShowWindow() => GetWindow<BatRunnerTool>("Protobuf 生成器");

    private void OnGUI()
    {
        GUILayout.Space(10);
        if (GUILayout.Button("执行生成脚本 (Generate)", GUILayout.Height(40)))
        {
            RunBatScript();
        }
    }

    private void RunBatScript()
    {
        // 确保路径正确（假设 bat 在项目根目录）
        string batPath = Path.GetFullPath(Path.Combine(Application.dataPath, "Configs/ProtoGenerate.bat"));

        if (!File.Exists(batPath))
        {
            UnityEngine.Debug.LogError($"[Protobuf] 找不到文件: {batPath}");
            return;
        }

        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            // 使用 /c 来执行脚本，确保路径带引号防止空格导致出错
            Arguments = $"/c \"\"{batPath}\"\"",
            UseShellExecute = false,        // 必须为 false 才能重定向输出
            RedirectStandardOutput = true,   // 开启输出重定向
            RedirectStandardError = true,    // 开启错误重定向
            CreateNoWindow = true,           // 不显示黑窗口
            StandardOutputEncoding = Encoding.GetEncoding("GB2312"), // 防止中文乱码
            WorkingDirectory = Path.GetDirectoryName(batPath)
        };

        try
        {
            using (Process process = Process.Start(startInfo))
            {
                // 等待进程结束
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(output))
                    UnityEngine.Debug.Log($"[Output]:\n{output}");

                if (!string.IsNullOrEmpty(error))
                    UnityEngine.Debug.LogError($"[Error]:\n{error}");

                UnityEngine.Debug.Log("<color=green>Protobuf 处理脚本运行完毕</color>");
                AssetDatabase.Refresh(); // 运行完自动刷新资源
            }
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError($"运行异常: {e.Message}");
        }
    }
}