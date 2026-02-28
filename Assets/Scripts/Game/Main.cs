using UnityEngine;

namespace Xuan
{
    public class Main : MonoBehaviour
    {
        private void Start()
        {
            Kernel.Inst.RegisterModule(new GameFSM());

            Kernel.Inst.Run();
        }

    }
}