using Xuan.Common;

namespace Xuan.Push
{
    public interface IPushModule
    {
        void Push();    
    }
    public interface IPushProvider
    {
        byte[] GetPushData();
    }
    public class PushModule : IModule, IPushModule
    {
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

        public void Push()
        {
            throw new System.NotImplementedException();
        }
    }
}