namespace Xuan.Singleton
{
    public class MainClass
    {
        public static void Main(String[] args)
        {
            // for (int i = 0; i < 10; i++)
            // {
            //     new Thread(() => { Singleton.GetInstance(); }).Start();
            // }
            // Singleton s1 = Singleton.GetInstance();

            // Type type = Type.GetType("Xuan.Singleton.Singleton");
            // ConstructorInfo[] ctors = type.GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance);
            // Singleton s2 = (Singleton)ctors[0].Invoke(null);
            // var fieldInfo = type.GetField("isOK", BindingFlags.NonPublic | BindingFlags.Static);
            // fieldInfo.SetValue("isOK", false);
            // Singleton s1 = (Singleton)ctors[0].Invoke(null);

            // Console.WriteLine(s1.GetHashCode());
            // Console.WriteLine(s2.GetHashCode());
            // IPhone iphone = new();
            // AndroidToIPhoneAdapter adapter = new();
            // AndroidCharger androidCharger = new();
            // adapter.androidCharger = androidCharger;
            // iphone.Charge(adapter);
            EagerSingleton.GetInstance();
        }
    }

    public class Singleton
    {
        private static bool isOK;
        private Singleton()
        {
            lock (o)
            {
                if (isOK)
                {
                    throw new Exception("拦截反射构造~~~");
                }
                else
                {
                    isOK = true;
                }
                // if (singleton != null)
                // {
                //     throw new Exception("intercept ctor");
                // }
            }
        }
        private volatile static Singleton singleton;
        private static object o = new();
        public static Singleton GetInstance()
        {
            // lock (o)
            {
                if (singleton == null)
                {
                    singleton = new Singleton();
                    Console.WriteLine("i am created once");
                }
            }

            return singleton;
        }
    }
    public class IPhone
    {
        public void Charge(IIPhoneCharge iphoneCharge)
        {
            iphoneCharge.IPhoneCharge();
            Console.WriteLine("iphone is charging");
        }
    }
    public interface IIPhoneCharge
    {
        void IPhoneCharge();
    }
    public interface IAndroidCharger
    {
        void AndroidCharge();
    }
    public class AndroidCharger : IAndroidCharger
    {
        public void AndroidCharge()
        {
            Console.WriteLine("android charging");
        }
    }
    public class AndroidToIPhoneAdapter : IIPhoneCharge
    {
        public IAndroidCharger androidCharger;
        public void IPhoneCharge()
        {
            androidCharger.AndroidCharge();
        }
    }
    public class EagerSingleton
    {
        private static EagerSingleton singleton;

        public static EagerSingleton GetInstance()
        {
            return StaticSingleton.GetInstance();
        }

        private static class StaticSingleton
        {
            public static EagerSingleton GetInstance()
            {
                if (singleton == null)
                {
                    singleton = new EagerSingleton();
                    Console.WriteLine("create eager singleton");
                }
                return singleton;
            }
        }
    }
}