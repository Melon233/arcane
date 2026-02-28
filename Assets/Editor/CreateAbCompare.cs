using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Xuan
{
    public class CreateAbCompare
    {
        [MenuItem("Tools/Generate Ab Manifest")]
        public static void GenerateAbManifest()
        {
            DirectoryInfo di = Directory.CreateDirectory(Application.dataPath + "/AB/Mac/");
            var fileInfos = di.GetFiles();
            var abCompareInfo = "";
            foreach (var fileInfo in fileInfos)
            {
                if (fileInfo.Extension == "")
                {
                    Debug.Log("文件名：" + fileInfo.Name);
                    abCompareInfo += fileInfo.Name + " " + fileInfo.Length + " " + Md5.Inst.GetMd5(fileInfo.FullName);
                    abCompareInfo += "\n";
                }
            }
            Debug.Log(abCompareInfo);

            File.WriteAllText(Application.dataPath + "/AB/Mac/abCompareInfo.txt", abCompareInfo);
            AssetDatabase.Refresh();
        }

        [MenuItem("Tools/Upload AB and Compare Manifest")]
        public static void UploadAbAndCompareManifest()
        {
            DirectoryInfo di = Directory.CreateDirectory(Application.dataPath + "/AB/Mac/");
            var fileInfos = di.GetFiles();
            var abCompareInfo = "";
            foreach (var fileInfo in fileInfos)
            {
                if (fileInfo.Extension == "" || fileInfo.Extension == ".txt")
                {
                    Upload(fileInfo.FullName, fileInfo.Name, "http://127.0.0.1:8080");
                }
            }
        }

        public static async Task UploadAsync(
        string filePath,
        string fileName,
        string baseUrl = "http://localhost:8080",
        CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空", nameof(filePath));
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("文件名不能为空", nameof(fileName));

            var fullPath = Path.GetFullPath(filePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("文件不存在", fullPath);

            var uploadUrl = baseUrl.TrimEnd('/') + "/upload";

            using var client = new HttpClient();
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(fileName), "filename");

            var fileBytes = File.ReadAllBytes(fullPath);
            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", fileName);

            using var response = await client.PostAsync(uploadUrl, content, cancellationToken);
            // var responseText = await response.Content.ReadAsStringAsync();

            // if (!response.IsSuccessStatusCode)
            //     throw new HttpRequestException($"上传失败: {response.StatusCode}, {responseText}");

            // // 简单解析 {"ok":true,"path":"xxx"}
            // if (responseText.Contains("\"path\":\""))
            // {
            //     var start = responseText.IndexOf("\"path\":\"") + 8;
            //     var end = responseText.IndexOf('"', start);
            //     if (end > start)
            //         return responseText.Substring(start, end - start);
            // }

            // return responseText;
        }

        /// <summary>
        /// 同步封装：上传本地文件到服务器。
        /// </summary>
        public static void Upload(string filePath, string fileName, string baseUrl = "http://localhost:8080")
        {
            UploadAsync(filePath, fileName, baseUrl).GetAwaiter().GetResult();
        }
    }
}