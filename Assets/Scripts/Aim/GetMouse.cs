using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Nuevo sistema de inputs

public class GetMouse : MonoBehaviour
{
    [SerializeField] Vector3 ScreenPosition;
    public Transform CameraPos;

    void Update()
    {
        // Obtener la posición del mouse desde el nuevo sistema de inputs
        Vector2 mousePos = Mouse.current.position.ReadValue();
        ScreenPosition = new Vector3(mousePos.x, mousePos.y, Camera.main.nearClipPlane + 8);

        Ray ray = Camera.main.ScreenPointToRay(ScreenPosition);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

        if (Physics.Raycast(ray, out RaycastHit collider))
        {
            Debug.Log("HITTING THE BALL");
        }

        Vector3 new_pos = Camera.main.ScreenToWorldPoint(ScreenPosition);
        transform.position = new_pos;
    }
}