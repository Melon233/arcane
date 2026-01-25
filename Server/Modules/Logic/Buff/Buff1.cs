namespace Xuan.Server.Buff
{
    public class Buff1 : Buff
    {
        public Buff1(IBuffAttacher attacher, IBuffTaker taker) : base(attacher, taker)
        {
        }

        public override void OnUpdate(float dt)
        {
            base.OnUpdate(dt);
            taker.SetHp(taker.GetHp() + 10);
        }
    }
}