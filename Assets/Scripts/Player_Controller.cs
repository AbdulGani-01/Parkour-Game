using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    public float movement = 10f;
    public Rigidbody2D rb;

void Start()
    {
        transform.position = new Vector2(0f, -3f);
        transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        if (!FindFirstObjectByType<Game_Manager>().Gamestart)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            rb.gravityScale = -Mathf.Abs(rb.gravityScale);
            transform.rotation = Quaternion.Euler(180, 0, 0);
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            rb.gravityScale = Mathf.Abs(rb.gravityScale);
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (Input.GetKey(KeyCode.RightArrow))
            rb.linearVelocity = new Vector2(movement, rb.linearVelocity.y);

        else if (Input.GetKey(KeyCode.LeftArrow))
            rb.linearVelocity = new Vector2(-movement, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            FindFirstObjectByType<Game_Manager>().GameOver();
            Debug.Log("Game Over");
        }
    }
}