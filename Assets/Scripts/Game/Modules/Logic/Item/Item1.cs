// using System.Numerics;
// using Xuan.Buff;

// namespace Xuan.Item
// {
//     public class Item1 : Item
//     {
//         public Item1(ItemModule itemModule, Vector3 pos) : base(itemModule, pos)
//         {

//         }
//         public override void OnUse()
//         {
//             //前后摇在这里处理
//             var targets = itemModule.collisionModule.Overlap(this.pos, 1f);
//             foreach (IBuffTaker target in targets)
//             {
//                 itemModule.buffModule.Damage(target, 10f);
//                 target.ChangeHp(10f);
//             }
//         }
//     }
// }