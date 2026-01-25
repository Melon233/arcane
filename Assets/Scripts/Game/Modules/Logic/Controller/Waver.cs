using System.Collections.Generic;
using UnityEngine;

namespace Xuan
{
    public class Waver : MonoBehaviour
    {
        public GameObject obj;
        public Vector3 volume = new(10, 1, 10);
        public float interval = 1;
        public Vector3 origin = Vector3.zero;
        public List<Floater> points;
        private void Start()
        {
            for (int x = 0; x < volume.x; x++)
            {
                for (int y = 0; y < volume.y; y++)
                {
                    for (int z = 0; z < volume.z; z++)
                    {
                        var go = Instantiate(obj, origin + new Vector3((((z & 1) == 0 ? 0 : 0.5f) + x) * interval, y * interval, z * interval * 0.866f), Quaternion.identity);
                        var floater = go.GetComponent<Floater>();
                        floater.phase = go.transform.position.x + go.transform.position.y + go.transform.position.z;
                        points.Add(floater);
                    }
                }
            }
        }
        private void Update()
        {
            for (int i = 0; i < points.Count; i++)
            {
                var oriPos = points[i].oriPos;
                var posOffset = points[i].posOffset;
                var waveSpeed = points[i].waveSpeed;
                var phase = points[i].phase;
                var waveLen = points[i].waveLen;

                var t = Lerp.Coser(0, 1, (Time.time * waveSpeed + phase) / waveLen) - 0.5f;
                points[i].transform.SetPositionAndRotation(oriPos + posOffset * t, Quaternion.identity);
            }
        }
    }
}