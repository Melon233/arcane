using System.Collections.Generic;
using Xuan.Buff;
using Xuan.Infra;

namespace XuanSkill
{
    public interface ISkillModule : IModule
    {
        // void OnInject(IPlayerModule playerModule, IBuffModule buffModule);
        // void UseSkill(ISkillUser skillUser, int SkillId, float[] parameters);
    }

    // public interface ISkillUser : IIdProvider, IBuffAttacher, IBuffTaker
    // {
    // }
    // public class SkillModule : ISkillModule
    // {
    //     Dictionary<int, Skill> skills = new();
    //     public IPlayerModule playerModule;
    //     public IBuffModule buffModule;

    //     public void OnInject(IPlayerModule playerModule, IBuffModule buffModule)
    //     {
    //         this.playerModule = playerModule;
    //         this.buffModule = buffModule;
    //     }

    //     public void UseSkill(ISkillUser skillUser, int skillId, float[] parameters)
    //     {
    //         if (skills.TryGetValue(skillId, out var skill))
    //         {
    //             skill.OnUse(parameters);
    //         }
    //     }

    //     public void OnCreate()
    //     {
    //         throw new System.NotImplementedException();
    //     }

    //     public void OnUpdate(float dt)
    //     {
    //         throw new System.NotImplementedException();
    //     }

    //     public void OnFixedUpdate()
    //     {
    //         throw new System.NotImplementedException();
    //     }

    //     public void OnDelete()
    //     {
    //         throw new System.NotImplementedException();
    //     }
    // }
}