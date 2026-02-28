using System.Collections.Generic;
using Xuan.Infra;

namespace Xuan.Buff
{
    //我提供什么
    public interface IBuffModule : IModule
    {
        void AttachBuff(IBuffAttacher attacher, IBuffTaker taker, int buffEnum);
        float Damage(IBuffTaker taker, float damage);
        void Recover(IBuffTaker taker, float recover);
    }

    //我需要什么
    public interface IBuffAttacher : IIdProvider
    {
    }

    public interface IBuffTaker
    {
        float GetHp();
        void SetHp(float newHp);
        float GetSpeed();
        void SetSpeed(float newSpeed);

        void ChangeHp(float dHp);
        void ChangeSpeed(float dSpeed);
    }

    public class BuffModule : IBuffModule
    {
        private Dictionary<int, Buff> buffs;

        public float Damage(IBuffTaker taker, float damage)
        {
            foreach (var buff in buffs.Values)
            {
                if (buff.taker == taker)
                {
                    buff.OnCalcDamage(taker, ref damage);
                }
            }
            foreach (var buff in buffs.Values)
            {
                if (buff.taker == taker)
                {
                    buff.OnCalcTakeDamage(taker, ref damage);
                }
            }
            taker.ChangeHp(damage);
            return damage;
        }

        public void AttachBuff(IBuffAttacher attacher, IBuffTaker taker, int buffEnum)
        {
            Buff buff;
            switch (buffEnum)
            {
                case 1:
                    buff = new Buff1(attacher, taker);
                    break;
                case 2:
                    buff = new Buff2(attacher, taker);
                    break;
                default:
                    return;
            }
            buffs.Add(buffs.Count, buff);
        }

        public void CalcDamage()
        {
            throw new System.NotImplementedException();
        }

        public void Recover(IBuffTaker taker, float recover)
        {
            taker.ChangeHp(recover);
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnInject()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            foreach (var buff in buffs.Values)
            {
                buff.OnUpdate(dt);
            }
        }

        public void OnFixedUpdate()
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnStart()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate()
        {
            throw new System.NotImplementedException();
        }
    }
}