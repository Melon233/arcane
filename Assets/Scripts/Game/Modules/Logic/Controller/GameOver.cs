using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{
    public class GameOver : MonoBehaviour
    {
        public AudioSource audioSource;
        public AudioClip harmony;
        public AudioClip levelup;
        private bool hasTriggered;
        public GameObject self;
        public AudioClip endBgm;
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Player" && hasTriggered == false)
            {
                hasTriggered = true;
                self.GetComponent<CharacterController>().enabled = false;
                GameOverPerform().Forget();
            }
        }

        private async UniTask GameOverPerform()
        {
            SwitchBgmSmooth(audioSource, endBgm).Forget();
            audioSource.PlayOneShot(harmony);
            MoveMask(self.transform.position + Vector3.right * 0.5f, 1.5f).Forget();
            // await UniTask.Delay(TimeSpan.FromSeconds(1.5f));
            // audioSource.PlayOneShot(levelup);
            // await UniTask.Delay(TimeSpan.FromSeconds(1.5f));
        }

        private async UniTask MoveMask(Vector3 targetPos, float duration)
        {
            var time = 0f;
            var startPosition = transform.position;
            while (time < duration)
            {
                var t = Lerp.Quintic(0, 1, time / duration);
                transform.position = Vector3.Lerp(startPosition, targetPos, t);
                time += Time.deltaTime;
                await UniTask.Yield();
            }
            transform.position = targetPos;
            gameObject.transform.position = self.transform.position + Vector3.right * 0.2f + Vector3.up * 0.35f;
            gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 90f, 0));
            gameObject.transform.parent = self.transform;
            self.GetComponent<CharacterController>().enabled = true;
        }

        private async UniTask SwitchBgmSmooth(AudioSource audioSource, AudioClip clip)
        {
            var timer = 0f;
            var easeOutDuration = 1f;
            var easeInDuration = 1f;
            while (timer < easeOutDuration)
            {
                timer += Time.deltaTime;
                var t = timer / easeOutDuration;
                var volume = Lerp.Quintic(1f, 0f, t);
                audioSource.volume = volume;
                await UniTask.Yield();
            }
            audioSource.clip = clip;
            audioSource.Play();
            timer = 0f;
            while (timer < easeInDuration)
            {
                timer += Time.deltaTime;
                var t = timer / easeInDuration;
                var volume = Lerp.Quintic(0f, 1f, t);
                audioSource.volume = volume;
                await UniTask.Yield();
            }
        }
    }
}