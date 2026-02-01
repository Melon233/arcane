using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// namespace Xuan
// {
public class Dragger : MonoBehaviour
{
    public GameObject curDragObj;

    public float lastMouseX;
    public float lastMouseY;
    public bool isDragging;
    public float sensitivity = 0.5f;
    public Keyboard keyboard;
    public Mouse mouse;
    public CharacterController self;
    public GameObject selfOnWhichDragger;
    private void Start()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;
        self = GetComponent<CharacterController>();
    }
    // private void Update()
    // {

    // }
    private void Update()
    {
        if (mouse.leftButton.wasPressedThisFrame && isDragging == false)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                Debug.Log("命中物体: " + hit.collider.name);
                Debug.Log("命中点: " + hit.point);
                Debug.Log("法线: " + hit.normal);

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Dragger"))
                {
                    curDragObj = hit.collider.gameObject;
                    isDragging = true;
                }
                else
                {
                    isDragging = false;
                    curDragObj = null;
                }
                lastMouseX = Input.mousePosition.x;
                lastMouseY = Input.mousePosition.y;
            }
        }
        if (mouse.leftButton.wasReleasedThisFrame && isDragging == true)
        {
            isDragging = false;
            curDragObj = null;
        }
        if (isDragging)
        {
            float mouseX = Input.mousePosition.x;
            float mouseY = Input.mousePosition.y;
            float deltaX = (mouseX - lastMouseX) * sensitivity;
            float deltaY = (mouseY - lastMouseY) * sensitivity;
            lastMouseX = mouseX;
            lastMouseY = mouseY;
            // Vector3 move = new Vector3(deltaX, deltaY, 0);
            Vector3 move = curDragObj.transform.localScale.x > curDragObj.transform.localScale.z ? new Vector3(deltaX, 0, 0) : new Vector3(0, 0, deltaY);
            // var oriY = curDragObj.transform.position.y;
            var rb = curDragObj.GetComponent<Rigidbody>();
            // rb.MovePosition(rb.position + move);
            rb.linearVelocity = move;
            if (selfOnWhichDragger == curDragObj)
            {
                self.Move(move * Time.deltaTime);
            }
        }
    }
}
// }