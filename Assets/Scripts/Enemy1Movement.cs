using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy1Movement : MonoBehaviour
{

    public float speed = 11f;
    public Transform pointA;
    public Transform pointB;

    private Transform currentTarget;
    private SpriteRenderer spriteRenderer;

    public int pointsOnDefeat = 100;
    // Start is called before the first frame update
    void Start()
    {
        pointA = GameObject.Find("PointA").transform;
        pointB = GameObject.Find("PointB").transform;

        currentTarget = pointA;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.position) < 1f)
        {
            if (currentTarget == pointA)
            {
                currentTarget = pointB;
            }
            else
            {
                currentTarget = pointA;
            }
            FlipSprite();
            Debug.Log("Moving to " + currentTarget.name);
        }


    }

    void FlipSprite()
    {
        if (currentTarget.position.x > transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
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

    public void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointsOnDefeat);
        }
    }
}
