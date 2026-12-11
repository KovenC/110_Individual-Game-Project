using UnityEngine;
using UnityEngine.InputSystem;

public class IsoMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    Rigidbody2D rb;
    bool controlsEnabled = true;
    float horizontal;
    float vertical;
    Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;

        if (!enabled)
        {
            movement = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Update()
    {
        if (!controlsEnabled)
        {
            movement = Vector2.zero;
            return;
        }

        horizontal = 0f;
        vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (Keyboard.current.rightArrowKey.isPressed)
            {
                horizontal += 1f;
            }

            if (Keyboard.current.upArrowKey.isPressed)
            {
                vertical += 1f;
            }

            if (Keyboard.current.downArrowKey.isPressed)
            {
                vertical -= 1f;
            }
        }

        // Create movement vector from input
        movement = new Vector2(horizontal, vertical).normalized;
    }

    private void FixedUpdate()
    {
        if (!controlsEnabled)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement * moveSpeed;
    }
}
