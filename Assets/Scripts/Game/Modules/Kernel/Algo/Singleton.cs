using GameplayPb;

namespace Xuan
{
    public class Singleton<T> where T : Singleton<T>, new()
    {
        public static T Inst => Nested.Instance;
        protected Singleton() { }

        private class Nested
        {
            internal static readonly T Instance = new();
        }
    }
}