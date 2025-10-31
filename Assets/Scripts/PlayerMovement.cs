using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;



public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    public int health = 3;

    public float damageCooldown = 3f;

    private float lastDamageTime = -Mathf.Infinity;

    public TextMeshProUGUI healthText;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    public void TakeDamage(int damageVal)
    {
        if (Time.time - damageCooldown >= lastDamageTime)
        {
            lastDamageTime = Time.time;

            health -= damageVal;
            // update the health UI
            healthText.text = "Health = " + health;

            Debug.Log("Health = " + health);

            if (health <= 0)
            {
                SceneManager.LoadScene("Defeat");
                // Destroy(gameObject);
                Debug.Log("You died!");
            }
        }
    }

   // public IEnumerator Flash()
  //  {

  //  }
}
