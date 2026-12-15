using UnityEngine;

public class BG : MonoBehaviour
{
    private float Speed = 3f;
    public Rigidbody2D rb;

    void Start()
    {
        
    }

    void Update()
    {
        rb.linearVelocity = Vector2.left * Speed;

        if (transform.position.x <= -36)
        {
            Destroy(gameObject);
        }
    }
}
