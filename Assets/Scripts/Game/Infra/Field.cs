using System;
using System.Collections.Generic;

namespace Xuan.Infra
{
    public class Field<T> where T : struct
    {
        private T val;
        private List<Action<T, T>> actions = new();
        public void Listen(Action<T, T> action)
        {
            actions.Add(action);
        }

        public void Set(T val)
        {
            if (this.val.Equals(val)) return;
            foreach (var action in actions)
            {
                action(this.val, val);
            }
            this.val = val;
        }
        public T Get()
        {
            return val;
        }
    }
}