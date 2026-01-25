using System;
using Unity.Mathematics;
using UnityEngine;

namespace Xuan
{
    public class Perliner : MonoBehaviour
    {
        public Vector3 volume;
        public float heightFactor;
        public GameObject obj;
        private void Start()
        {
            for (int i = 0; i < volume.x; i++)
            {
                for (int j = 0; j < volume.z; j++)
                {
                    Instantiate(obj, new Vector3(i, heightFactor * Mathf.PerlinNoise(i * 0.1f, j * 0.1f), j), Quaternion.identity);
                }
            }
        }
        private void Update()
        {

        }
    }
}