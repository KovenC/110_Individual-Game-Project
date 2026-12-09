using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Movement2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerAnimationController))]
[RequireComponent(typeof(GameTimer))]

public class PlayerRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 1.5f;

    // 0 = no checkpoint reached
    // 1-5 = most recently reached respawn checkpoint
    // 6 = victory

    public int checkpointProgress = 0;

    private Movement2D movement;
    private Rigidbody2D rb;
    private PlayerAnimationController playerAnimation;

    private Vector2 currentRespawnPosition;

    private bool isDead = false;
    private bool hasWon = false;
    private GameTimer gameTimer;

    public bool IsDead => isDead;
    public bool HasWon => hasWon || ScoreCounter.victoryAchieved;

    private void Awake()
    {
        movement = GetComponent<Movement2D>();
        rb = GetComponent<Rigidbody2D>();
        playerAnimation = GetComponent<PlayerAnimationController>();

        // Save the player's original starting position.
        currentRespawnPosition = rb.position;
    }

    public void Die()
    {
        // Prevent death after victory or multiple death events.
        if (isDead || hasWon || ScoreCounter.victoryAchieved)
            return;

        isDead = true;

        // Play death animation.
        playerAnimation.SetDead(true);
        // Disable player movement.
        movement.SetControlsEnabled(false);
        // Stop remaining momentum.
        rb.linearVelocity = Vector2.zero;

        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (hasWon)
            yield break;

        // Move the player to the most recent checkpoint.
        rb.position = currentRespawnPosition;

        // Reset physics.
        rb.linearVelocity = Vector2.zero;

        // Reset movement-related values.
        movement.SetConveyorSpeed(0f);
        movement.isGrounded = false;

        // Restore player controls.
        movement.SetControlsEnabled(true);

        // Stop death animation.
        playerAnimation.SetDead(false);
        
        // Finish the respawn.
        isDead = false;

        // Restore the timer to its starting value.
        gameTimer.ResetTimer();
    }

    public void SetCheckpoint(int checkpointNumber, Transform respawnPoint)
    {
        // Ignore checkpoints after victory or while dead.
        if (hasWon || isDead || ScoreCounter.victoryAchieved)
            return;

        // Validate checkpoint number.
        if (checkpointNumber < 1 || checkpointNumber > 6)
        {
            Debug.LogError("Invalid checkpoint number: " + checkpointNumber);
            return;
        }

        // Ignore checkpoints already reached.
        if (checkpointNumber <= checkpointProgress)
            return;

        // Checkpoint 6 ends the game.
        if (checkpointNumber == 6)
        {
            checkpointProgress = 6;
            hasWon = true;

            Debug.Log("Final checkpoint reached! Victory!");

            ScoreCounter.Victory(movement, rb);

            return;
        }

        // Checkpoints 1-5 require a respawn position.
        if (respawnPoint == null)
        {
            Debug.LogError(
                "Checkpoint " + checkpointNumber +
                " is missing its respawn point!"
            );

            return;
        }

        // Save the new checkpoint.
        checkpointProgress = checkpointNumber;

        currentRespawnPosition = respawnPoint.position;

        Debug.Log("Checkpoint " + checkpointNumber + " reached!");
    }
}
