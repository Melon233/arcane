using Xuan.Common;
using Xuan.Push;

namespace Xuan.Server.Monster
{
    public interface IMonsterModule : IModule
    {

    }
    public class MonsterModule : IMonsterModule, IPushProvider
    {
        public byte[] GetPushData()
        {
            throw new System.NotImplementedException();
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            throw new System.NotImplementedException();
        }
    }
}