using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{//自由 自我实现 爱  上位者支配  真我
    public class DoorKeeperSay : MonoBehaviour
    {
        public bool isSaying;
        public float sayInterval = 5f;
        public TextFlower textFlower;
        private List<string> sayList = new List<string>()
        {
            "高塔之王垂怜游离的孤魂",
            "扬弃往昔累累，摇曳，升华",
            "空白之人，请寻得真我",
        };
        private void Start()
        {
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