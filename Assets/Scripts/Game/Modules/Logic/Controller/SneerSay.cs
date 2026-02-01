using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{//自由 自我实现 爱  上位者支配  真我
    public class SneerSay : MonoBehaviour
    {
        public bool isSaying;
        public float sayInterval = 5f;
        public TextFlower textFlower;
        private List<string> sayList = new List<string>()
        {
            "愚者诋毁，薪者赞颂",
            "以真我假面，忘却迷思",
            "为众神谱写高塔神话",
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