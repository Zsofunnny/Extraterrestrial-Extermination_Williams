using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    private float burstDelay = 2.0f;
    private int burstCount = 5;
    private float timeBetweenShots = 0.1f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ShootRoutine());
    }

    IEnumerator ShootRoutine()
    {
        while (true)
        {
            for (int i = 0; i < burstCount; i++)
            {
                Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                yield return new WaitForSeconds(timeBetweenShots);
            }

            yield return new WaitForSeconds(burstDelay - (burstCount * timeBetweenShots));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
