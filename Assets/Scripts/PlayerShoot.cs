using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{

    public GameObject bulletPrefab;
    public Transform firepoint;

    public float fireRate = 0.5f;
    private float nextFireTime = 0.0f;
    // Start is called before the first frame update
    void ShootUpwards()
    {
        Instantiate(bulletPrefab, firepoint.position, firepoint.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time > nextFireTime)
        {
            ShootUpwards();
            nextFireTime = Time.time + fireRate;
        }
    }
}
