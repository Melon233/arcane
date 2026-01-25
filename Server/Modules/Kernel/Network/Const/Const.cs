using System.Runtime.InteropServices;

namespace Xuan.Server.Network
{
    public static class Const
    {
        public static readonly int BUFFER_SIZE = 1024 * 10;
        public static readonly int headLen = Marshal.SizeOf<PacketHead>();
    }

    public enum ConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Reconnecting,
        Disposed
    }
}