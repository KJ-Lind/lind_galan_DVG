using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoutFollow : MonoBehaviour
{
  [SerializeField]
  private Transform[] routes;

  private int routeIndex;

  private float tParam;

  private Vector3 playerPos;

  public float speedModifier;

  private bool corotineAllowed;

  public bool FollowPathRot = true;

    // Start is called before the first frame update
    void Start()
    {
      routeIndex = 0;
      tParam = 0;
      corotineAllowed = true;
    }

    // Update is called once per frame
    void Update()
    {
    if (corotineAllowed) StartCoroutine(FollowTheRoute(routeIndex));
    }

  private IEnumerator FollowTheRoute(int routeNum)
  {
    corotineAllowed = false;

    Vector3 p0 = routes[routeNum].GetChild(0).position;
    Vector3 p1 = routes[routeNum].GetChild(1).position;
    Vector3 p2 = routes[routeNum].GetChild(2).position;
    Vector3 p3 = routes[routeNum].GetChild(3).position;

    while(tParam < 1)
    {
      tParam += Time.deltaTime * speedModifier;

      playerPos = Mathf.Pow(1 - tParam, 3) * p0 +
                  3 * Mathf.Pow(1 - tParam, 2) * tParam * p1 +
                  3 * (1 - tParam) * Mathf.Pow(tParam, 2) * p2 +
                  Mathf.Pow(tParam, 3) * p3;

      transform.position = playerPos;

      Vector3 direction = 3 * Mathf.Pow(1 - tParam, 2) * (p1 - p0) +
                          6 * (1 - tParam) * tParam * (p2 - p1) +
                          3 * Mathf.Pow(tParam, 2) * (p3 - p2);

      if(direction != Vector3.zero && FollowPathRot)
      {
        transform.rotation = Quaternion.LookRotation(direction);
      }

      yield return new WaitForEndOfFrame();
    }

    tParam = 0;

    routeIndex += 1; 

    if(routeIndex >= routes.Length) routeIndex = 0;

    corotineAllowed = true;

  }

}
