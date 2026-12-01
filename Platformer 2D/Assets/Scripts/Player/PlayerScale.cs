using UnityEngine;

public class PlayerScale : MonoBehaviour
{
    public bool shrink = false;

    Rigidbody2D rb;
    Transform scale;
    void Start()
    {
        scale = GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Shrink script
    public void ShrinkPlayer()
    {
        scale.transform.localScale = new Vector3(1, 1, 1);
        rb.gravityScale = 3;
        shrink = true;
    }
}
