using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    Rigidbody2D rb;
    CapsuleCollider2D feet;
    BoxCollider2D body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        feet = GetComponent<CapsuleCollider2D>();
        body = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (feet.IsTouchingLayers(LayerMask.GetMask("Enemy")) && collision.gameObject.CompareTag("Enemies"))
        {
            Destroy(collision.gameObject);
            rb.AddForce(Vector2.up * 10, ForceMode2D.Impulse);
        }
        else if (body.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            FindAnyObjectByType<PlayerHealth>().ChangePlayerHealth();
        }
        else if (collision.gameObject.CompareTag("Hazard"))
        {
            FindAnyObjectByType<PlayerHealth>().InstaKill();
        }
    }
}
