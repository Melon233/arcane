using System.Collections.Generic;
using Xuan.Network;
using Xuan.Spec;

namespace Xuan
{
    public static class Root
    {
        public static INetwork network = new NetworkModule();
    }
}