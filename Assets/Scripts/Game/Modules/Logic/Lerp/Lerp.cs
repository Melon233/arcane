using System;
using UnityEngine;
using Xuan.Infra;

namespace Xuan
{
    public class Lerp : Singleton<Lerp>
    {
        public static float PI = 3.1415926f;
        public static float Linear(float start, float end, float t)
        {
            return start + (end - start) * t;
        }

        public static float Cubic(float start, float end, float t)
        {
            return start + (end - start) * t * t * (-2 * t + 3);
        }

        public static float Quintic(float start, float end, float t)
        {
            return start + (end - start) * t * t * t * (t * (6 * t - 15) + 10);
        }

        public static float Hepta(float start, float end, float t)
        {
            return start + (end - start) * t * t * t * t * (t * (t * (-20 * t + 70) - 84) + 35);
        }

        public static float Coser(float start, float end, float t)
        {
            return start + (end - start) * (0.5f - 0.5f * Mathf.Cos(PI * t));
        }
        // public static float PerlinLinear(float x, float seed = default)
        // {

        // }
        // public static float PerlinQuadratic(float x, float y, int seed = default)
        // {

        // }
        // public static float PerlinCubic(float x, float y, float z, int seed = default)
        // {

        // }
    }
}