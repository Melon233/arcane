using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{
    public class FoxKeeperSay : MonoBehaviour
    {
        public bool isSaying;
        public float sayInterval = 5f;
        public TextFlower textFlower;
        private List<string> sayList = new List<string>()
        {
            "滂沱因律薪火浮沉于黎明永夜",
            "空天圣堂昔者凝视着你",
            "带上我的眼睛",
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