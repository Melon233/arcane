using UnityEngine;
using Xuan.Buff;
using Xuan.Item;
using Xuan.Network;
using XuanCollision;
using XuanPlayer;
using XuanSkill;

namespace Xuan.Boot
{
    public class Bootloader : MonoBehaviour
    {
        public static Bootloader Instance;
        public INetworkModule networkModule = new NetworkModule();

        private IPlayerModule playerModule = new PlayerModule();
        private ISkillModule skillModule = new SkillModule();
        private IItemModule itemModule = new ItemModule();
        private IBuffModule buffModule = new BuffModule();
        private ICollisionModule collisionModule = new CollisionModule();


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

        }

        private void Start()
        {
            // TcpServer tcpServer = new();
            // tcpServer.Start(8080);

            playerModule.OnCreate();
            skillModule.OnCreate();
            itemModule.OnCreate();
            buffModule.OnCreate();
            collisionModule.OnCreate();

            skillModule.OnInject(playerModule, buffModule);
            itemModule.OnInject(collisionModule, buffModule);
        }

        private void FixedUpdate()
        {
        }
    }
}