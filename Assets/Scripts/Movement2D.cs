using UnityEngine;
using UnityEngine.InputSystem;

public class Movement2D : MonoBehaviour
{
    // Regions help visually organize your code into sections
    #region Variables
    // Headers are like titles for the Unity inspector
    [Header("Movement Variables")]

    /* In C# if you do not specify a variable modifier (i.e. public, private, protected), it defaults to private
    The private variable modifier stops other scripts from accessing those variables */
    Rigidbody2D rb;
    SpriteRenderer sprite;

    // SerializeField allows you to see private variables in the inspector while keeping them private
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpForce = 8f;
    float conveyorSpeed;
    public bool isGrounded;
    bool controlsEnabled = true;
    bool jumpRequested; // A boolean to check if the player has requested a jump.
    float movement; // The horizontal movement of the player

    // Wall Jump Variables
    [SerializeField] float wallJumpForce = 8f;
    [SerializeField] float wallJumpHorizontalForce = 8f;
    [SerializeField] float wallCheckDistance = 0.15f;
    bool isTouchingWall;
    bool canWallJump;
    int wallDirection;
    bool wallJumpLocked;

    #endregion // Marks the end of the region

    #region Unity Methods

    // Shuts off controls if needed (death)
    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;

        if (!enabled)
        {
            movement = 0f;
            jumpRequested = false;
            conveyorSpeed = 0f;
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        // GetComponent is used to get the component of the object this script is attached to
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (!controlsEnabled)
        {
            return;
        }

        movement = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                movement -= 1f;
            }

            if (Keyboard.current.rightArrowKey.isPressed)
            {
                movement += 1f;
            }

            // Marks that the character has jumped, which will stay this way until GroundCheck says otherwise.
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
        }

        UpdateSpriteDirection();
    }

    // FixedUpdate is used for physics calculations and is called 50 times a second
    private void FixedUpdate()
    {
        if (!controlsEnabled)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Check whether the player is pressing against a wall.
        CheckWall();

        // Reset wall jump availability after leaving the wall.
        if (!isTouchingWall)
        {
            canWallJump = true;
            wallJumpLocked = false;
        }

        // You don't need to multiply the movement by Time.deltaTime because the physics calculations are already frame-rate independent
        rb.linearVelocity = new Vector2(
            (movement * moveSpeed) + conveyorSpeed,
            rb.linearVelocity.y
        );

        // Handle the jump request
        if (jumpRequested)
        {
            Jump();
            jumpRequested = false; // Reset the jump request flag
        }
    }

    #endregion

    #region Custom Methods

    /// <summary>
    /// This method is used to update the sprite direction based on the player's movement
    /// </summary>
    private void UpdateSpriteDirection()
    {
        // Flips the sprite based on the direction the player is moving
        if (movement > 0f)
        {
            sprite.flipX = true;
        }
        else if (movement < 0f)
        {
            sprite.flipX = false;
        }
    }

    /// <summary>
    /// This method is used to make the player jump
    /// </summary>
    private void Jump()
    {
        // Normal ground jump
        if (isGrounded)
        {
            Debug.Log("Player Jumped");

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            return;
        }

        // Wall jump
        if (isTouchingWall && canWallJump && !wallJumpLocked)
        {
            Debug.Log("Player Wall Jumped");

            rb.linearVelocity = new Vector2(
                -wallDirection * wallJumpHorizontalForce,
                wallJumpForce
            );

            // Prevent another wall jump until the player leaves the wall
            wallJumpLocked = true;
            canWallJump = false;
        }
    }

    /// <summary>
    /// Checks whether the player is pressing against a wall.
    /// </summary>
    private void CheckWall()
    {
        isTouchingWall = false;
        wallDirection = 0;

        // Only detect walls when the player is actively moving.
        if (movement == 0f || isGrounded)
        {
            return;
        }

        // Determine which direction the player is moving.
        int direction = movement > 0f ? 1 : -1;

        Collider2D playerCollider = GetComponent<Collider2D>();

        Bounds bounds = playerCollider.bounds;

        // Position the box just outside the player's collider.
        Vector2 origin = new Vector2(
            bounds.center.x + direction * (bounds.extents.x + 0.02f),
            bounds.center.y
        );

        Vector2 boxSize = new Vector2(
            0.05f,
            bounds.size.y * 0.8f
        );

        LayerMask wallLayers = LayerMask.GetMask("Ground", "Platform");

        RaycastHit2D hit = Physics2D.BoxCast(
            origin,
            boxSize,
            0f,
            Vector2.right * direction,
            wallCheckDistance,
            wallLayers
        );

        if (hit.collider != null)
        {
            isTouchingWall = true;
            wallDirection = direction;
        }
    }
}
