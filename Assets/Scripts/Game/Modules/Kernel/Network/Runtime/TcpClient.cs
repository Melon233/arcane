using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Cysharp.Threading.Tasks;
using Xuan.Spec;

using UnityEngine;
namespace Xuan.Network
{
    /// <summary>
    /// 1.可重试连接
    /// 2.发送接收
    public class TcpClient : ISocket
    {
        private Socket socket;
        private IPEndPoint ipEndPoint;
        private CancellationTokenSource cts = new();

        private byte[] buffer;
        private int tail;
        private ConcurrentQueue<Packet> sendQueue = new();
        private ConcurrentQueue<Packet> receiveQueue = new();
        private SemaphoreSlim sendSignal = new SemaphoreSlim(0);
        private DataParser dataParser;

        public TcpClient(string ip, int port)
        {
            InitClient(ip, port);
        }

        private void InitClient(string ip, int port)
        {
            dataParser = new DataParser();
            buffer = new byte[Const.BUFFER_SIZE];
            IPAddress.TryParse(ip, out var ipAddress);
            ipEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            Connect().Forget();
        }

        private async UniTask Connect()
        {
            socket?.Dispose();
            socket = new(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp)
            {
                DualMode = true,
                NoDelay = true
            };
            try
            {
                await socket.ConnectAsync(ipEndPoint);
                Debug.Log($"连接成功{ipEndPoint}");

                SendTask(cts.Token).Forget();
                ReceiveTask(cts.Token).Forget();
            }
            catch (Exception e)
            {
                Debug.Log($"TCP 连接失败{e}");
            }
        }

        private async UniTask SendTask(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (sendQueue.TryDequeue(out var packet))
                {
                    if (socket.Connected)
                    {
                        socket.SendAsync(dataParser.Encode(packet), SocketFlags.None, cts.Token).AsTask().AsUniTask().Forget();
                    }
                }
                else
                {
                    await sendSignal.WaitAsync();
                }
            }
        }
        private async UniTask ReceiveTask(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                int n = await socket.ReceiveAsync(buffer.AsMemory(tail, 100), SocketFlags.None);

                if (n == 0)
                {
                    break;
                }
                //todo dzx-需要处理粘包和半包

                while (dataParser.Decode(buffer, ref tail, out var packet))
                {
                    receiveQueue.Enqueue(packet);
                }
            }
        }
        private void DeleteClient()
        {
            cts?.Cancel();
            cts.Dispose();
        }



        public void SendPacket(Packet packet)
        {
            if (packet == null || !socket.Connected)
            {
                return;
            }
            sendQueue.Enqueue(packet);
            sendSignal.Release();
        }
        public void ReceivePacket(Packet packet)
        {
            throw new System.NotImplementedException();
        }

    }
}