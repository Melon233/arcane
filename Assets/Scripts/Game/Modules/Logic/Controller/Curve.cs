using UnityEngine;

namespace Xuan
{
    public class Curve : MonoBehaviour
    {
        public Vector3 posOffset;
        public Vector3 rotOffset;
        private Vector3 oriPos;
        private Quaternion oriRot;
        public float dt;
        private void Start()
        {
            oriPos = transform.position;
            oriRot = transform.rotation;
        }
        private void Update()
        {
            var t = Mathf.PingPong(Time.time, dt) / dt;

            transform.SetPositionAndRotation(new Vector3(
                Lerp.Hepta(oriPos.x, oriPos.x + posOffset.x, t),
                Lerp.Hepta(oriPos.y, oriPos.y + posOffset.y, t),
                Lerp.Hepta(oriPos.z, oriPos.z + posOffset.z, t)
            ), Quaternion.Slerp(oriRot, oriRot * Quaternion.Euler(rotOffset.x, rotOffset.y, rotOffset.z), Lerp.Hepta(0f, 1f, t)));
        }
    }
}