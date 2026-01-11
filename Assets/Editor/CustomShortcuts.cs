using UnityEditor;
using UnityEngine;

namespace Xuan.Editor
{
    public class CustomShortcuts
    {
        [MenuItem("CustomShortcuts/ToggleActive _D")]
        private static void ToggleActive()
        {
            Transform selTrans = Selection.activeTransform;
            if (selTrans == null) return;
            selTrans.gameObject.SetActive(!selTrans.gameObject.activeSelf);
        }
    }
}