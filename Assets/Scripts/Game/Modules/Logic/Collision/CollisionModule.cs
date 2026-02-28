using System.Collections.Generic;
using System.Numerics;
using Xuan.Buff;
using Xuan.Infra;

namespace XuanCollision
{
    public interface ICollisionModule : IModule
    {
        List<IBuffTaker> Overlap(Vector3 center, float radius);
    }
    public class CollisionModule : ICollisionModule
    {
        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnFixedUpdate()
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            throw new System.NotImplementedException();
        }

        public List<IBuffTaker> Overlap(Vector3 center, float radius)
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