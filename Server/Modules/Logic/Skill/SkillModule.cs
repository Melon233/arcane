using System.Collections.Generic;
using UnityEngine;
using Xuan.Buff;
using Xuan.Common;
using Xuan.Push;
using Xuan.Server.Player;

namespace Xuan.Server.Skill
{
    public interface ISkillModule : IModule
    {
        void OnInject(IPlayerModule playerModule, IBuffModule buffModule);
        void UseSkill(ISkillUser skillUser, int SkillId, float[] parameters);
    }

    public interface ISkillUser : IIdProvider, IBuffAttacher, IBuffTaker
    {
    }
    public class SkillModule : ISkillModule, IPushProvider
    {
        Dictionary<int, Skill> skills = new();
        public IPlayerModule playerModule;
        public IBuffModule buffModule;

        public void OnInject(IPlayerModule playerModule, IBuffModule buffModule)
        {
            this.playerModule = playerModule;
            this.buffModule = buffModule;
        }

        public void UseSkill(ISkillUser skillUser, int skillId, float[] parameters)
        {
            if (skills.TryGetValue(skillId, out var skill))
            {
                skill.OnUse(parameters);
            }
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public byte[] GetPushData()
        {
            throw new System.NotImplementedException();
        }
    }
}