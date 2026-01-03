using UnityEngine;
using UnityEngine.InputSystem;
namespace Name
{
    public class ScanLine : MonoBehaviour
    {
        private Mouse mouse;
        public Terrain terrain;
        private Material material;
        private float scanDistance;
        public float scanSpeed;
        void Start()
        {
            mouse = Mouse.current;
            material = terrain.materialTemplate;
        }

        // Update is called once per frame
        void Update()
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Vector3 mousePoint = mouse.position.ReadValue();
                if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePoint), out RaycastHit hit))
                {
                    material.SetVector("_ScanOrigin", hit.point);
                    scanDistance = 0f;
                }
            }
            scanDistance += Time.deltaTime * scanSpeed;
            material.SetFloat("_ScanDistance", scanDistance);
        }
    }
}

