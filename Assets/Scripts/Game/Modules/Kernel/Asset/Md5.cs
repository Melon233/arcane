using System.IO;
using System.Security.Cryptography;
using System.Text;
using Xuan.Infra;

namespace Xuan
{
    public class Md5 : Singleton<Md5>
    {
        public string GetMd5(string filePath)
        {
            if (!File.Exists(filePath)) return null;
            using var md5 = MD5.Create();
            using var stream = File.OpenRead(filePath);

            var hash = md5.ComputeHash(stream);
            var sb = new StringBuilder();
            foreach (var byt in hash)
                sb.Append(byt.ToString("x2"));
            return sb.ToString();
        }
    }
}