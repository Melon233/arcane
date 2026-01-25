using Xuan.Buff;
using Xuan.Common;
using Xuan.Server.Item;
using Xuan.Server.Skill;

namespace Xuan.Server.Player
{
    public class Player : ISkillUser, IItemUser, IBuffTaker, IObject
    {
        //to sync
        private float hp;
        private int state;

        //not to sync
        private float speed;
        private float attack;

        public void ChangeHp(float dHp)
        {
            throw new System.NotImplementedException();
        }

        public void ChangeSpeed(float dSpeed)
        {
            throw new System.NotImplementedException();
        }

        public byte[] GetBytes()
        {
            throw new System.NotImplementedException();
        }

        public void GetEnum()
        {
            throw new System.NotImplementedException();
        }

        public float GetHp()
        {
            throw new System.NotImplementedException();
        }

        public void GetId()
        {
            throw new System.NotImplementedException();
        }

        public float GetSpeed()
        {
            throw new System.NotImplementedException();
        }

        public void SetHp(float newHp)
        {
            throw new System.NotImplementedException();
        }

        public void SetSpeed(float newSpeed)
        {
            throw new System.NotImplementedException();
        }
    }
}