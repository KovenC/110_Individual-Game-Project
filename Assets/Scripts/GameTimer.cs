
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField, Min(0f)] private float startingTime = 60f;

    // The player's remaining time.
    [SerializeField] private float timeRemaining;

    private PlayerRespawn playerRespawn;

    // Prevents the timer from repeatedly triggering death.
    private bool timerExpired = false;

    // Allows other scripts to read the remaining time.
    public float TimeRemaining => timeRemaining;

    private void Awake()
    {
        playerRespawn = GetComponent<PlayerRespawn>();

        // Initialize the timer when the game starts.
        timeRemaining = Mathf.Max(0f, startingTime);
    }

    private void Update()
    {
        

        // Decrease the remaining time.
        timeRemaining -= Time.deltaTime;

        // Check whether the timer has expired.
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerExpired = true;

            // Kill the player through their existing respawn system.
            playerRespawn.Die();
        }
    }

    public void ResetTimer()
    {
        // Restore the original starting time.
        timeRemaining = Mathf.Max(0f, startingTime);

        // Allow the timer to expire again.
        timerExpired = false;
    }
}
