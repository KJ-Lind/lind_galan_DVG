using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoutMaker : MonoBehaviour
{

  [SerializeField]
  private Transform[] pathPoints;

  private Vector3 gizmosPosition;

  private void OnDrawGizmos()
  {
    for(float t = 0; t <= 1; t += 0.05f)
    {
      gizmosPosition = Mathf.Pow(1 - t, 3) * pathPoints[0].position +
                       3 * Mathf.Pow(1 - t, 2) * t * pathPoints[1].position +
                       3 * (1-t) * Mathf.Pow(t, 2) * pathPoints[2].position +
                       Mathf.Pow(t, 3) * pathPoints[3].position;

      Gizmos.DrawSphere(gizmosPosition, 0.25f);
    }

    Gizmos.DrawLine(new Vector3(pathPoints[0].position.x, pathPoints[0].position.y, pathPoints[0].position.z),
                    new Vector3(pathPoints[1].position.x, pathPoints[1].position.y, pathPoints[1].position.z));

    Gizmos.DrawLine(new Vector3(pathPoints[2].position.x, pathPoints[2].position.y, pathPoints[2].position.z),
                    new Vector3(pathPoints[3].position.x, pathPoints[3].position.y, pathPoints[3].position.z));
  }
}
