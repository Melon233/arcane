// using Xuan.Item;
// using XuanPlayer;
// using XuanSkill;

// namespace XuanRouter
// {
//     public interface IRouterModule
//     {
//         void OnInject(IPlayerModule playerModule, ISkillModule skillModule, IItemModule itemModule);
//         //和协议一一对应
//         void IPlayerUseSkill(int playerId, int skillId, float[] parameters);
//         void IPlayerUseItem(int playerId, int itemId);
//     }
//     public class RouterModule : IRouterModule
//     {
//         protected IPlayerModule playerModule;
//         protected ISkillModule skillModule;
//         protected IItemModule itemModule;

//         public void IPlayerUseSkill(int playerId, int skillId, float[] parameters)
//         {
//             var skillUser = playerModule.GetSkillUser(playerId);
//             skillModule.UseSkill(skillUser, skillId, parameters);
//         }

//         public void IPlayerUseItem(int playerId, int itemId)
//         {
//             var itemUser = playerModule.GetItemUser(playerId);
//             itemModule.UseItem(itemUser, itemId);
//         }

//         public void OnInject(IPlayerModule playerModule, ISkillModule skillModule, IItemModule itemModule)
//         {
//             this.playerModule = playerModule;
//             this.skillModule = skillModule;
//             this.itemModule = itemModule;
//         }
//     }
// }