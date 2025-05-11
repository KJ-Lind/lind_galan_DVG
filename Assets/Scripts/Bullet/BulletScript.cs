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
        transform.position += transform.right * speed * Time.deltaTime;
        _lifeTime += Time.deltaTime;

        if (_lifeTime >= MAX_LIFE_TIME)
        {
            Disable();
        }
    }

    private void Disable()
    {
        _lifeTime = 0f;
        gameObject.SetActive(false);
    }
}