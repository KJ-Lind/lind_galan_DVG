using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Nuevo sistema de inputs

public class GetMouse : MonoBehaviour
{
    [SerializeField] Vector3 ScreenPosition;
    public Transform CameraPos;
    public Vector3 WorldPos;
    public Transform plr;


    void Update()
    {
        //CameraPos.rotation = plr.rotation;

        // Obtener la posición del mouse desde el nuevo sistema de inputs
        ScreenPosition = Mouse.current.position.ReadValue();

        ScreenPosition.z = Camera.main.nearClipPlane + 8;

        WorldPos = Camera.main.ScreenToWorldPoint(ScreenPosition);

        Ray ray = Camera.main.ScreenPointToRay(WorldPos);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

        if (Physics.Raycast(ray, out RaycastHit collider))
        {
            
        }

        Vector3 new_pos = Camera.main.ScreenToWorldPoint(ScreenPosition);
        transform.position = WorldPos;
    }
}