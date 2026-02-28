// using System.Collections.Generic;
// using XuanSkill;
// using XuanSync;
// using Xuan.Infra;
// using Xuan.Item;

// namespace XuanPlayer
// {
//     //我提供什么
//     public interface IPlayerModule : IModule
//     {
//         ISkillUser GetSkillUser(int playerId);
//         IItemUser GetItemUser(int playerId);
//     }

//     //我需要什么


//     public class PlayerModule : IPlayerModule, ISyncDataProvider
//     {
//         protected Dictionary<int, Player> players = new();

//         public ISkillUser GetSkillUser(int playerId)
//         {
//             if (players.TryGetValue(playerId, out var player))
//             {
//                 return player;
//             }
//             return null;
//         }

//         public IItemUser GetItemUser(int playerId)
//         {
//             if (players.TryGetValue(playerId, out var player))
//             {
//                 return player;
//             }
//             return null;
//         }

//         public void OnCreate()
//         {
//             throw new System.NotImplementedException();
//         }

//         public void OnUpdate(float dt)
//         {
//             throw new System.NotImplementedException();
//         }

//         public void OnFixedUpdate()
//         {
//             throw new System.NotImplementedException();
//         }

//         public void OnDelete()
//         {
//             throw new System.NotImplementedException();
//         }

//         public byte[] GetSyncData()
//         {
//             foreach (var kv in players)
//             {
//                 kv.Value.GetBytes();
//             }
//             return null;
//         }

//         public void SetSyncData(byte[] bytes)
//         {
//             throw new System.NotImplementedException();
//         }

//         public List<int> GetActions()
//         {
//             throw new System.NotImplementedException();
//         }

//         public byte[] GetPushData()
//         {
//             throw new System.NotImplementedException();
//         }
//     }
// }