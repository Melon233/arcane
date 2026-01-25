using GameplayPb;
using Google.Protobuf;
using Xuan.Server.Network;

namespace Xuan.Server.Spec
{
    public class Packet
    {
        public PacketHead head;
        public IMessage body;
    }
}