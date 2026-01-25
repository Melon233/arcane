using GameplayPb;
using UnityEngine;
using Xuan.Boot;

namespace Xuan.Presentaion
{
    public class Player : MonoBehaviour
    {
        private GameplayPb.Player player = new()
        {
            Transform = new()
        };

        private void Start()
        {
        }

        private void Update()
        {
        }

        private void FixedUpdate()
        {
            player.Transform.Pos = transform.position.ToNetVector3();
            Bootloader.Instance.networkModule.Send(1, new UpdateTransformReq()
            {
                Transform = player.Transform,
            });
        }
    }
}