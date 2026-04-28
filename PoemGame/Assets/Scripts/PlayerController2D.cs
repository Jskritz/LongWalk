using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Optional Jump")]
    public bool allowJump = false;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public float removeBlockChance = 0.01f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;

    ScreenKiler screenKiller;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        screenKiller = FindAnyObjectByType<ScreenKiler>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0)
        {
            if (Random.value < removeBlockChance)
            {
                screenKiller.RemoveRandomBlock();
            }
            
        }

        // if (allowJump && Input.GetKeyDown(KeyCode.Space) && isGrounded)
        // {
        //     rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        // }
    }

    private void FixedUpdate()
    {
        if (allowJump && groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}