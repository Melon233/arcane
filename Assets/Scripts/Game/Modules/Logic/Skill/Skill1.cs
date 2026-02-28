// namespace XuanSkill
// {
//     public class Skill1 : Skill
//     {
//         public Skill1(SkillModule skillModule, ISkillUser user) : base(skillModule, user)
//         {
//         }

//         public override void OnUse(float[] parameters)
//         {
//             var target = parent.playerModule.GetSkillUser((int)parameters[0]);
//             parent.buffModule.AttachBuff(skillUser, skillUser, 1);
//             parent.buffModule.AttachBuff(skillUser, skillUser, 2);
//             parent.buffModule.AttachBuff(skillUser, skillUser, 3);
//             var damage = parent.buffModule.Damage(target, 30f);
//             parent.buffModule.Recover(skillUser, damage * 0.5f);
//         }
//     }
// }