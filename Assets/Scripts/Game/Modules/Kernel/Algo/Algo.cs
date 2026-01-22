using System;

namespace Xuan
{
    public class Singleton<T> where T : Singleton<T>, new()
    {
        public static T Inst;
        private Singleton() { }
        public class Nested
        {
            private Nested() { }

        }
    }
}