using Xuan.Infra;

namespace Xuan.Monster
{
    public interface IMonsterModule : IModule
    {

    }
    public class MonsterModule : IMonsterModule
    {
        public byte[] GetPushData()
        {
            throw new System.NotImplementedException();
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnFixedUpdate()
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

        public void OnStart()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate()
        {
            throw new System.NotImplementedException();
        }
    }
}