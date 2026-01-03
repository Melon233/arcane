using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Xuan.Network;
using Xuan.Spec;

namespace Xuan.Server
{
    public class Session
    {
        public readonly long seesionId;
        public readonly Guid guid;
        private Socket socket;
        private readonly TcpServer tcpServer;

        // private readonly byte[] buffer;
        private DoubleBuffer buffer;
        private ConcurrentQueue<Packet> sendQueue = new();
        private ConcurrentQueue<Packet> receiveQueue = new();
        private SemaphoreSlim sendSignal = new SemaphoreSlim(0);
        private DataParser dataParser;

        private CancellationToken token;

        public Session(Guid guid, Socket socket, TcpServer tcpServer, CancellationToken token)
        {
            this.guid = guid;
            this.socket = socket;
            this.tcpServer = tcpServer;
            this.token = token;
            // buffer = new byte[Const.BUFFER_SIZE];
            buffer = new();
            dataParser = new DataParser();
        }

        public async UniTaskVoid Start()
        {
            SendTask(token).Forget();
            ReceiveTask(token).Forget();
        }

        private async UniTask SendTask(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (sendQueue.TryDequeue(out var packet))
                {
                    if (socket.Connected)
                    {
                        socket.SendAsync(dataParser.Encode(packet), SocketFlags.None, token).AsTask().AsUniTask().Forget();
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
                // int n = await socket.ReceiveAsync(buffer.AsMemory(tail, 100), SocketFlags.None);
                int n = await socket.ReceiveAsync(buffer.GetWriteMemory(), SocketFlags.None);
                buffer.MoveTail(n);

                // tail += n;
                if (n == 0)
                {
                    break;
                }
                //todo dzx-需要处理粘包和半包
                Debug.Log($"server get data {n}");

                // while (dataParser.Decode(buffer, ref tail, out var packet))
                // {
                //     receiveQueue.Enqueue(packet);
                // }
                while (true)
                {
                    var offset = dataParser.Decode(buffer.OfferBytes(), out var packet);
                    if (offset == 0)
                    {
                        break;
                    }
                    buffer.MoveHead(offset);
                    receiveQueue.Enqueue(packet);
                }
            }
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