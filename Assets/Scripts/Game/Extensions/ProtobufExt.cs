using Xuan.Infra;

namespace Xuan
{
    public static class ProtobufExt
    {
        public static UnityEngine.Vector3 ToGameVector3(this GameplayPb.Vector3 vec)
        {
            return new UnityEngine.Vector3(vec.X.ToGameFloat(), vec.Y.ToGameFloat(), vec.Z.ToGameFloat());
        }
        public static GameplayPb.Vector3 ToNetVector3(this UnityEngine.Vector3 vec)
        {
            return new GameplayPb.Vector3()
            {
                X = vec.x.ToNetInt(),
                Y = vec.y.ToNetInt(),
                Z = vec.z.ToNetInt()
            };
        }

        public static int ToNetInt(this float gameFloat)
        {
            return (int)(gameFloat * Config.FloatToIntFactor);
        }
        public static float ToGameFloat(this int netInt)
        {
            return netInt * Config.IntToFloatFactor;
        }
    }
}