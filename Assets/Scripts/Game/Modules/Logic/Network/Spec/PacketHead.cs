using System.Runtime.InteropServices;

namespace Xuan.Network
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PacketHead
    {
        public int bodyLen;
        public int type;
        public long tick;
    }
}