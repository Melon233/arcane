using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{
    public class FirstBridge : MonoBehaviour
    {
        public List<GameObject> blockList;
        // public float startY;
        private float targetYOffset = 20f;
        private float buildDuration = 1f;
        private float buildInterval = 0.5f;
        public bool eager;
        public bool hasTriggered;
        private void Start()
        {
            foreach (var block in blockList)
            {
                block.transform.position = new Vector3(block.transform.position.x, block.transform.position.y - targetYOffset, block.transform.position.z);
            }
            if (eager)
                BuildBridge().Forget();

        }

        public async UniTask BuildBridge()
        {
            foreach (var block in blockList)
            {
                BuildBlock(block).Forget();
                await UniTask.Delay(TimeSpan.FromSeconds(buildInterval));
            }
        }

        private async UniTask BuildBlock(GameObject block)
        {
            var timer = 0f;
            var startY = block.transform.position.y;
            var targetY = startY + targetYOffset;
            while (timer < buildDuration)
            {
                timer += Time.deltaTime;
                var t = timer / buildDuration;
                var y = Lerp.Quintic(startY, targetY, t);
                block.transform.position = new Vector3(block.transform.position.x, y, block.transform.position.z);
                await UniTask.Yield();
            }
            block.transform.position = new Vector3(block.transform.position.x, targetY, block.transform.position.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player") && hasTriggered == false)
            {
                BuildBridge().Forget();
                hasTriggered = true;
            }
        }
    }
}