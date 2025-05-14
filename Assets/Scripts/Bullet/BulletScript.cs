using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private const float MAX_LIFE_TIME = 5f;
    private float _lifeTime = 0f;

    public float speed = 5f;

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        _lifeTime += Time.deltaTime;

        Destroy(gameObject, MAX_LIFE_TIME);
    }
}