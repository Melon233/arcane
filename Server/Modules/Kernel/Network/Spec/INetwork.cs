using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Unity.VisualStudio.Editor;
using XuanSpec;
using Xuan.Spec;

namespace Xuan.Server.Network
{
    public interface INetworkModule : IModule
    {
        void Send(int type, object obj);
        // void
    }

    public interface ISocket
    {
        void SendPacket(Packet packet);
        void ReceivePacket(Packet frame);
    }

    public enum ConnectionEventType
    {
        OnOpen,
        OnError,
        OnClose
    }

    public struct ConnectionEvent
    {
        public ConnectionEventType EventType;
        public string EventMessage;
    }
}