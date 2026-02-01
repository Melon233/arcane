using System.Globalization;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Xuan
{
    [RequireComponent(typeof(TMP_Text))]
    public class TextFlower : MonoBehaviour
    {
        public float printSpeed = 5f;
        private float interval;
        private TMP_Text tmp;
        private CancellationTokenSource tokenSource;


        private TMP_TextInfo textInfo;
        private TMP_MeshInfo[] meshInfos;
        private TMP_CharacterInfo[] charInfos;
        private int mainMatIndex;
        private Vector3[] oriVerts;

        public float scaleTime = 1f;
        private int charCnt;

        protected void Awake()
        {
            tmp = GetComponent<TMP_Text>();
            tokenSource = new();
            interval = 1 / printSpeed;
            // var str = "using System.Collections;using TMPro;using UnityEngine;namespace Xuanpublic class TextFlower : MonoBehaviourprivate WaitForSeconds waitForSeconds;";
            tmp.SetText("");

            textInfo = tmp.textInfo;
            meshInfos = tmp.textInfo.meshInfo;
            // SetTextFlow(str);

        }

        public void SetTextFlow(string text)
        {
            tokenSource.Cancel();
            tokenSource = new();
            tmp.SetText(text);
            tmp.ForceMeshUpdate();
            charInfos = tmp.textInfo.characterInfo;

            Type(tokenSource.Token).ContinueWith(() => { Debug.Log($"打了{tmp.textInfo.characterInfo.Length}个字符"); }).Forget();
            // await UniTask.Delay(5000);
            // tokenSource.Cancel();
        }

        private async UniTask Type(CancellationToken token)
        {
            for (int i = 0; i < charInfos.Length; i++)
            {
                if (!charInfos[i].isVisible) continue;
                var colors = textInfo.meshInfo[charInfos[i].materialReferenceIndex].colors32;
                SetCharAlpha(ref colors, charInfos[i].vertexIndex, 0);
            }

            tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            // for (int i = 0; i < textInfo.meshInfo.Length; i++)
            // {
            //     var meshInfo = meshInfos[i];
            //     meshInfo.mesh.vertices = meshInfo.vertices;
            //     meshInfo.mesh.colors32 = meshInfo.colors32;
            //     tmp.UpdateGeometry(meshInfo.mesh, i);
            // }
            for (int i = 0; i < charInfos.Length; i++)
            {
                if (!charInfos[i].isVisible) continue;
                var colors = textInfo.meshInfo[charInfos[i].materialReferenceIndex].colors32;
                SetCharAlpha(ref colors, charInfos[i].vertexIndex, 255);
                // for (int j = 0; j < 4; j++)
                // {
                //     colors[charInfos[i].vertexIndex + j].a = 255;
                // }
                ScaleChar(charInfos[i].materialReferenceIndex, charInfos[i].vertexIndex).Forget();
                tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
                await UniTask.Delay((int)(Mathf.Clamp01(interval - Time.deltaTime) * 1000), cancellationToken: token);
            }
        }
        private void SetCharAlpha(ref Color32[] colors, int vertIndex, byte alpha)
        {
            for (int i = 0; i < 4; i++)
            {
                colors[vertIndex + i].a = alpha;
            }
        }

        private async UniTask ScaleChar(int matIndex, int vertIndex)
        {
            var startTime = Time.time;
            var verts = meshInfos[matIndex].vertices;
            var oriVerts = new Vector3[] { verts[vertIndex], verts[vertIndex + 1], verts[vertIndex + 2], verts[vertIndex + 3] };
            float scale;
            do
            {
                scale = Lerp.Linear(0, 1, (Time.time - startTime) / interval);
                SetCharScale(verts, oriVerts, vertIndex, scale);
                await UniTask.Yield();
            } while (scale <= 0.98f);
            SetCharScale(verts, oriVerts, vertIndex, 1);

            Debug.Log($"第{vertIndex / 4 + 1}个字缩放完毕");
        }

        private void SetCharScale(Vector3[] verts, Vector3[] oriVerts, int vertIndex, float scale)
        {
            var center = 0.5f * (oriVerts[0] + oriVerts[2]);
            for (int i = 0; i < 4; i++)
            {
                verts[vertIndex + i] = center + (oriVerts[i] - center) * scale;
            }
            tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}