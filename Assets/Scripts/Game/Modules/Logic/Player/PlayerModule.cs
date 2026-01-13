using System.Collections.Generic;
using Xuan.Common;
using Xuan.Item;
using Xuan.Skill;

namespace Xuan.Player
{
    //我提供什么
    public interface IPlayerModule : IModule
    {
        ISkillUser GetSkillUser(int playerId);
        IItemUser GetItemUser(int playerId);
    }

    //我需要什么


    public class PlayerModule : IPlayerModule
    {
        protected Dictionary<int, Player> players = new();

        public ISkillUser GetSkillUser(int playerId)
        {
            if (players.TryGetValue(playerId, out var player))
            {
                return player;
            }
            return null;
        }

        public IItemUser GetItemUser(int playerId)
        {
            if (players.TryGetValue(playerId, out var player))
            {
                return player;
            }
            return null;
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
    }
}