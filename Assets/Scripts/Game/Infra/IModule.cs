namespace Xuan.Infra
{
    public interface IModule
    {
        void OnStart();
        void OnUpdate();
        void OnDelete();
    }
}