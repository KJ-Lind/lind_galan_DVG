using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShot : MonoBehaviour
{
    PlayerControls controls;
    
    public GameObject myBulletPrefab; 
    public Transform firePoint;

    public PlaySounds sound;

  public Transform CrossHair;

    public bool canShoot = false;
    
    public float bulletSpeed = 10f;   
    public float fireRate = 0.5f;      // La tasa de disparo (tiempo entre disparos)
    
    private float nextFireTime = 0f;   // Temporizador para controlar el tiempo de disparo

    void Awake()
    {
        controls = new PlayerControls();
        
        controls.Gameplay.Shoot.performed += ctx => Shoot();
    }

    void Update()
    {

        transform.transform.LookAt(CrossHair);

        //if (Time.time >= nextFireTime)
        //{
        //    if (canShoot == true)
        //    {
        //        Shoot();
        //        nextFireTime = Time.time + fireRate;  
        //    }
        //}
    }

    void Shoot()
    {

        GameObject bullet = Instantiate(myBulletPrefab, firePoint.position, firePoint.rotation);
        
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            rb.velocity = firePoint.forward * bulletSpeed;
        }

        sound.PlaySound(0);

    }
    
    void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    void OnDisable()
    {
        controls.Gameplay.Disable();
    }
}