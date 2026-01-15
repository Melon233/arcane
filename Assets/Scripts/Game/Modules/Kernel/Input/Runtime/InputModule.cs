using System.Collections.Generic;
using Xuan.Common;

namespace Xuan.Input
{
    public interface IInputModule
    {
        List<int> GetActions(int tick);
    }
    public class InputModule : IModule,IInputModule
    {
        List<List<int>> actions = new List<List<int>>();

        public List<int> GetActions(int tick)
        {
            return actions[tick];
        }

        public void OnCreate()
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
    }
}