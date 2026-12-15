using UnityEngine;
public class Obstacle : MonoBehaviour
{
    public float speed = 2f;
    public Rigidbody2D rb;

    void Start()
    {
        
    }

    void Update()
    {
        if (FindFirstObjectByType<Game_Manager>().state != Gamestate.playing)
            return;

        rb.linearVelocity = Vector2.left * speed;

        if (transform.position.x <= -11f)
            Destroy(gameObject);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
            FindFirstObjectByType<Game_Manager>().Score_Count();
    }
}