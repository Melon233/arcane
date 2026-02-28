using System.Numerics;

namespace Xuan.Infra
{
    public interface IIdProvider
    {
        void GetId();
        void GetEnum();
    }

    public interface IObject : IIdProvider
    {

    }

    public interface IModule
    {
        void OnCreate();
        void OnUpdate(float dt);
        void OnDelete();
    }

    public interface ITransformProvider
    {
        Vector3 GetPosition();
        void SetPosition(Vector3 pos);
    }
}