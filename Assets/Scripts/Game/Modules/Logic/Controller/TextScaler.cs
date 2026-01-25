using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Xuan
{
    [Obsolete]
    [RequireComponent(typeof(TMP_Text))]
    public class TextScaler : MonoBehaviour
    {
        public float amp;
        public float freq;
        public TMP_Text tmp;
        public int lastVisibleChar = -1;
        public float scaleTime = 1f;
        private TMP_TextInfo textInfo;
        private TMP_MeshInfo[] meshInfos;
        private TMP_CharacterInfo[] charInfos;
        private int mainMatIndex;
        private Vector3[] oriVerts;
        protected void Awake()
        {
            tmp = GetComponent<TMP_Text>();
            textInfo = tmp.textInfo;
            meshInfos = tmp.textInfo.meshInfo;
            charInfos = tmp.textInfo.characterInfo;
        }
        protected void LateUpdate()
        {
            int curChar = tmp.maxVisibleCharacters - 1;
            // if (oriVerts == null)
            // {
            //     var verts = meshInfos[mainMatIndex].mesh.vertices;
            //     Array.Copy(verts, oriVerts, verts.Length);
            // }
            for (int i = lastVisibleChar + 1; i < curChar; i++)
            {
                if (!charInfos[i].isVisible)
                    continue;
                lastVisibleChar = i;
                var charInfo = charInfos[i];
                var matIndex = charInfo.materialReferenceIndex;
                mainMatIndex = matIndex;
                var vertIndex = charInfo.vertexIndex;


                ScaleChar(matIndex, vertIndex).Forget();
            }

            // for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                var meshInfo = meshInfos[mainMatIndex];
                meshInfo.mesh.vertices = meshInfo.vertices;
                // tmp.UpdateGeometry(meshInfo.mesh, mainMatIndex);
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
                scale = Lerp.Linear(0, 1, (Time.time - startTime) / scaleTime);
                SetCharScale(verts, oriVerts, vertIndex, scale);

                await UniTask.Yield(PlayerLoopTiming.LastUpdate);
            } while (scale <= 0.99f);
            Debug.Log($"第{vertIndex / 4 + 1}个字符缩放完毕");
        }

        private void SetCharScale(Vector3[] verts, Vector3[] oriVerts, int vertIndex, float scale)
        {
            var center = 0.5f * (oriVerts[0] + oriVerts[2]);
            for (int i = 0; i < 4; i++)
            {
                verts[vertIndex + i] = center + (oriVerts[i] - center) * scale;
            }
        }
    }
}