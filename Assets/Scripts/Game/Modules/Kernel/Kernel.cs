using System;
using System.Collections.Generic;
using Xuan.Infra;

namespace Xuan
{
    public class Kernel : Singleton<Kernel>
    {
        private Dictionary<Type, IModule> modules = new();

        public void RegisterModule(IModule module)
        {
            modules.Add(module.GetType(), module);
        }

        public T GetModule<T>() where T : IModule
        {
            return (T)modules[typeof(T)];
        }

        public void Run()
        {
            foreach (var module in modules.Values)
            {
                module.OnStart();
            }
        }
    }
}