using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Xuan
{
    public class L2toL3 : MonoBehaviour
    {
        public Material heightFog;
        public AudioSource audioSource;
        public AudioClip bgm;
        private bool hasTriggered;
        private Color32 targetColor = new Color32(106, 200, 250, 255);
        private float targetFogHeight = 30f;
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Player" && hasTriggered == false)
            {
                FogHeightSmooth(targetFogHeight, 20f).Forget();
                SwitchFogColorSmooth(heightFog, targetColor, 2f).Forget();
                SwitchBgmSmooth(audioSource, bgm).Forget();
                hasTriggered = true;
            }
        }
        private async UniTask FogHeightSmooth(float targetHeight, float duration)
        {
            var timer = 0f;
            var startHeight = heightFog.GetFloat("_UpperEdge");
            while (timer < duration)
            {
                timer += Time.deltaTime;
                var t = Lerp.Quintic(0, 1, timer / duration);
                var height = Lerp.Quintic(startHeight, targetHeight, t);
                heightFog.SetFloat("_UpperEdge", height);
                await UniTask.Yield();
            }
            heightFog.SetFloat("_UpperEdge", targetHeight);

        }
        private async UniTask SwitchFogColorSmooth(Material heightFog, Color32 targetColor, float duration)
        {
            var timer = 0f;
            var startColor = heightFog.GetColor("_FogColor");
            while (timer < duration)
            {
                timer += Time.deltaTime;
                var t = Lerp.Quintic(0, 1, timer / duration);
                var color = Color32.Lerp(startColor, targetColor, t);
                heightFog.SetColor("_FogColor", color);
                await UniTask.Yield();
            }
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