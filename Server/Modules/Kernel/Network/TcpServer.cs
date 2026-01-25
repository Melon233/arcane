using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan.Server.Network
{
    public class TcpServer
    {
        private Socket listener;
        private long nextSessionId = 0;
        private ConcurrentDictionary<Guid, Session> sessions = new();
        private CancellationTokenSource cts = new();

        public void Start(int port)
        {
            listener = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp)
            {
                NoDelay = true,
                DualMode = true
            };
            listener.Bind(new IPEndPoint(IPAddress.Any, port));
            listener.Listen(100);
            ListenTask(cts.Token).Forget();
        }

        private async UniTaskVoid ListenTask(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Socket clientSocket = await listener.AcceptAsync().AsUniTask();
                CreateSession(clientSocket).Forget();
            }
        }

        private async UniTaskVoid CreateSession(Socket clientSocket)
        {
            clientSocket.NoDelay = true;
            Session session = new(Guid.NewGuid(), clientSocket, this, cts.Token);
            session.Start().Forget();
            sessions.TryAdd(session.guid, session);
            Debug.Log($"服务器接收TCP连接{clientSocket}");
        }
        private void DeleteSession(Guid guid)
        {
            sessions.TryRemove(guid, out var session);
            // session.Dispose()
        }
    }
}