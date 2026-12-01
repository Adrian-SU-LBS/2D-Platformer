using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    PlayerScale shrinkScript;
    bool isGrounded;
    Rigidbody2D rb;
    Vector2 moveInput;
    [SerializeField] float moveSpeed = 5.0f;

    [SerializeField] ContactFilter2D groundFilter;
    [SerializeField] float jumpForce = 20f;

    [SerializeField] float miniJumpForce = 10f;

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnJump()
    {
        Jump();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        shrinkScript = FindAnyObjectByType<PlayerScale>();
    }

    private void FixedUpdate()
    {
        isGrounded = rb.IsTouching(groundFilter);
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        if (isGrounded)
        {
            if (shrinkScript.shrink == true)
            {
                rb.AddForce(Vector2.up * miniJumpForce, ForceMode2D.Impulse);
            }
            else
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }
}
