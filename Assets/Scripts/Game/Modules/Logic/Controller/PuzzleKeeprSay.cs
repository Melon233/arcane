using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{
    public class PuzzleKeeperSay : MonoBehaviour
    {
        public bool isSaying;
        public float sayInterval = 3f;
        public TextFlower textFlower;
        private List<string> sayList = new List<string>()
        {
            "刻蚀以皎洁骨骼",
            "你我终究不是神明人子",
            "写下抹去罪行祝福之诗将是曾是记许忘却",
        };
        private void Start()
        {
            // StartSay().Forget();
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Player" && !isSaying)
            {
                isSaying = true;
                StartSay().Forget();
            }
        }

        public async UniTask StartSay()
        {
            foreach (var say in sayList)
            {
                textFlower.SetTextFlow(say);
                await UniTask.Delay(TimeSpan.FromSeconds(sayInterval));
            }
        }
    }
}