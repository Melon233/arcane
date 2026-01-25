using System;

namespace Xuan.Server.Buff
{
    public class Buff
    {
        public IBuffAttacher attacher;
        public IBuffTaker taker;
        protected Buff(IBuffAttacher attacher, IBuffTaker taker)
        {
            this.attacher = attacher;
            this.taker = taker;
        }

        public virtual void OnUpdate(float dt)
        {
            
        }

        public virtual void OnDelete()
        {
            
        }

        public virtual void OnCalcDamage(IBuffTaker taker, ref float damage)
        {
            
        }
        public virtual void OnCalcTakeDamage(IBuffTaker taker, ref float damage)
        {
            
        }
    }
}