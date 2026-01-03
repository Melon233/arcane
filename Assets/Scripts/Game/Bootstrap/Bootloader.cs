using GameplayPb;
using Google.Protobuf;
using UnityEngine;
using Xuan.Network;
using Xuan.Server;

namespace Xuan
{
    public class BootLoader : MonoBehaviour
    {
        private void Start()
        {
            TcpServer tcpServer = new();
            tcpServer.Start(8080);
        }

        private void FixedUpdate()
        {
            Root.network.OnUpdate();
        }
    }
}