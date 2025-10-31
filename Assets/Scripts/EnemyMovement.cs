using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    public float destroyYPosition = -5f;

    public AudioClip deathSound;

    public int pointsOnDefeat = 50;

    public int pointsForReachBottom = 150;

    
    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector2(transform.position.x, transform.position.y - (moveSpeed * Time.deltaTime));

        if (transform.position.y < destroyYPosition)
        {
            ScoreManager.Instance.LoseScore(pointsForReachBottom);
            Destroy(gameObject);
            
        }
    }

    public void Die()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointsOnDefeat);
           
        }
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
        }
    }

    public void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointsOnDefeat);
        }
    }

}
