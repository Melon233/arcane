using GameplayPb;
using Xuan.Spec;

namespace Xuan.Network
{
    public class NetworkModule : INetworkModule
    {
        private TcpClient tcpClient = new("127.0.0.1", 8080);
        private long tick;

        public void OnCreate()
        {

        }
        public void OnUpdate()
        {
            tick++;
        }

        public void OnDelete()
        {
        }


        public async void Send(int type, object obj)
        {
            Packet packet = new();

            switch (type)
            {
                case 1:
                    packet.head.tick = tick;
                    packet.head.type = type;
                    packet.body = (UpdateTransformReq)obj;
                    break;
            }
            tcpClient.SendPacket(packet);

        }

        public void OnStart()
        {
            throw new System.NotImplementedException();
        }
    }
}