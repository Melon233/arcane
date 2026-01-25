using UnityEngine;

namespace Xuan
{
    public class Floater : MonoBehaviour
    {
        public Vector3 posOffset;
        public Vector3 rotOffset;
        public Vector3 oriPos;
        public Quaternion oriRot;
        public float dt;
        public float phase;
        public float waveLen = 1;
        public float waveSpeed = 1;
        private void Start()
        {
            oriPos = transform.position;
            oriRot = transform.rotation;
        }
        // private void Update()
        // {
        //     transform.SetPositionAndRotation(new Vector3(
        //         Lerp.Coser(oriPos.x - posOffset.x / 2, oriPos.x + posOffset.x / 2, (Time.time * waveSpeed + phase) / waveLen),
        //         Lerp.Coser(oriPos.y - posOffset.y / 2, oriPos.y + posOffset.y / 2, (Time.time * waveSpeed + phase) / waveLen),
        //         Lerp.Coser(oriPos.z - posOffset.z / 2, oriPos.z + posOffset.z / 2, (Time.time * waveSpeed + phase) / waveLen)
        //     ), Quaternion.Slerp(oriRot, oriRot * Quaternion.Euler(rotOffset.x, rotOffset.y, rotOffset.z), Lerp.Hepta(0f, 1f, Time.time)));
        // }
    }
}