using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public float movement;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpForce = 18f;
    private bool isGrounded;

    private Animator animator;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        movement = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(movement * moveSpeed, rb.linearVelocity.y);

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        UpdateSpriteDirection();
        SetAnimation(movement);
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    private void UpdateSpriteDirection()
    {
        // Flips the sprite based on the direction the player is moving
        if (movement < 0f)
        {
            sprite.flipX = true;
        }
        else if (movement > 0f)
        {
            sprite.flipX = false;
        }
    }

    private void SetAnimation(float movement)
    {
        if (isGrounded)
        {
            if(movement == 0)
            {
                animator.Play("Idle");
            }
            else
            {
                animator.Play("Run");
            }
        }
        else
        {
            if(rb.linearVelocityY > 0)
            {
                animator.Play("Jump");
            }
            else
            {
                animator.Play("Fall");
            }
        }
    }

   // private void OnCollisionEnter2D(Collision2D collision)
    //{
       // if (collision.gameObject.CompareTag("Capital"))
        //{
           // animator.Play("Shock");

           // "Game Over"          
      //  }

        // if (collision.gameObject.CompareTag("erase"))
     //   {

       // }

        // if (collision.gameObject.CompareTag("symbol") && playername == erase)
   // }
}
