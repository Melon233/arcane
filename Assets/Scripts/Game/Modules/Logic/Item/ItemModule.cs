// using System.Collections.Generic;
// using System.Numerics;
// using Xuan.Buff;
// using XuanCollision;
// using Xuan.Infra;

// namespace Xuan.Item
// {
//     //我提供什么
//     public interface IItemModule : IModule
//     {
//         void OnInject(ICollisionModule collisionModule, IBuffModule buffModule);
//         void GenerateItem(Vector3 pos, int itemId);
//         void UseItem(IItemUser itemUser, int itemId);
//     }

//     //我需要什么
//     public interface IItemUser : IIdProvider, IBuffAttacher, IBuffTaker
//     {

//     }

//     public class ItemModule : IItemModule
//     {
//         protected Dictionary<int, Item> items = new();
//         public ICollisionModule collisionModule;
//         public IBuffModule buffModule;

//         public void GenerateItem(Vector3 pos, int itemId)
//         {
//             items.Add(items.Count, new Item1(this, pos));
//         }
//         public void UseItem(IItemUser itemUser, int itemId)
//         {
//             throw new System.NotImplementedException();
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

//         public void OnInject(ICollisionModule collisionModule, IBuffModule buffModule)
//         {
//             this.collisionModule = collisionModule;
//             this.buffModule = buffModule;
//         }

//         public byte[] GetPushData()
//         {
//             throw new System.NotImplementedException();
//         }
//     }
// }