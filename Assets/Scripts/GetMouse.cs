using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetMouse : MonoBehaviour
{
  [SerializeField] Vector3 ScreenPosition;
  public Transform CameraPos;


    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        ScreenPosition = Input.mousePosition;
        ScreenPosition.z = Camera.main.nearClipPlane + 8;
        
        Ray ray = Camera.main.ScreenPointToRay(ScreenPosition);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

        if(Physics.Raycast(ray, out RaycastHit collider))
        {
          Debug.Log("HITTING THE BALL");
        }

        Vector3 new_pos = Camera.main.ScreenToWorldPoint(ScreenPosition);
        
        transform.position = new_pos;
    }
}
