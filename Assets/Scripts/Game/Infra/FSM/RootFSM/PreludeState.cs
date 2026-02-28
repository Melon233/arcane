using DG.Tweening;

namespace Xuan
{
    public class PreludeState : IState
    {
        public void OnEnter()
        {
            Kernel.Inst.GetModule<IAssetModule>().LoadAsset("2d", "studio_logo_page");
            Kernel.Inst.GetModule<IAssetModule>().LoadAsset("2d", "game_logo_page");
        }

        public void OnExit()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            throw new System.NotImplementedException();
        }
    }
}