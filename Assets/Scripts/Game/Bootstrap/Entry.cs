using Xuan.Buff;
using Xuan.Collision;
using Xuan.Item;
using Xuan.Player;
using Xuan.Skill;

namespace Xuan.Entry
{
    public class Entry
    {
        public IPlayerModule playerModule = new PlayerModule();
        public ISkillModule skillModule = new SkillModule();
        public IItemModule itemModule = new ItemModule();
        public IBuffModule buffModule = new BuffModule();
        public ICollisionModule collisionModule = new CollisionModule();
        public void OnInit()
        {
            playerModule.OnCreate();
            skillModule.OnCreate();
            itemModule.OnCreate();
            buffModule.OnCreate();
            collisionModule.OnCreate();

            skillModule.OnInject(playerModule, buffModule);
            itemModule.OnInject(collisionModule, buffModule);
        }
    }
}