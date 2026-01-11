using GameplayPb;
using Google.Protobuf;
using Xuan.Network;

namespace Xuan.Spec
{
    public class Packet
    {
        public PacketHead head;
        public IMessage body;
    }
}