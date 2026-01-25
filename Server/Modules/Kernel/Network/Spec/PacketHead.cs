using System.Runtime.InteropServices;

namespace Xuan.Server.Network
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PacketHead
    {
        public int bodyLen;
        public int type;
        public long tick;
    }
}