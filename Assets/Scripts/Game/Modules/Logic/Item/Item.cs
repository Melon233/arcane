// using System.Numerics;
// using UnityEngine.UIElements;
// using Xuan.Infra;

// namespace Xuan.Item
// {
//     public class Item : IObject, ITransformProvider
//     {
//         public IItemUser user;
//         public ItemModule itemModule;
//         public Vector3 pos;

//         public Item(ItemModule itemModule, Vector3 pos)
//         {
//             this.itemModule = itemModule;
//             this.pos = pos;
//         }
//         public virtual void OnGet(IItemUser itemUser)
//         {

//         }
//         public virtual void OnUse()
//         {

//         }
//         public void GetEnum()
//         {
//             throw new System.NotImplementedException();
//         }

//         public void GetId()
//         {
//             throw new System.NotImplementedException();
//         }

//         public Vector3 GetPosition()
//         {
//             return pos;
//         }

//         public void SetPosition(Vector3 pos)
//         {
//             this.pos = pos;
//         }
//     }
// }