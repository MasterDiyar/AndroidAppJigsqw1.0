using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class DragAndDrop : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
    }

    
    void OnMouseUp() => isDragging = false;
    

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            Vector2 mousePos = GetMouseWorldPos();
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject) {
                isDragging = true;
                offset = transform.position - (Vector3)mousePos;
            }
        }
        if (isDragging && Mouse.current.leftButton.isPressed)
            transform.position = GetMouseWorldPos() + offset;
        
        if (Mouse.current.leftButton.wasReleasedThisFrame)
            isDragging = false;
        
    }
    void OnMouseDown()
    {
        Debug.Log("Нажал на: " + gameObject.name);
        offset = transform.position - GetMouseWorldPos();
    }

    void OnMouseDrag()
    {
        Debug.Log("Тащу...");
        transform.position = GetMouseWorldPos() + offset;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Mouse.current.position.ReadValue();

        mousePoint.z = _camera.WorldToScreenPoint(transform.position).z;

        return _camera.ScreenToWorldPoint(mousePoint);
    }
    
    
}
