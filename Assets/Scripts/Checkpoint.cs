using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    [SerializeField, Range(1, 6)]
    private int checkpointNumber = 1;
    public bool HasWon = false;
    [SerializeField]
    private Transform respawnPoint;
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player =
            other.GetComponentInParent<PlayerRespawn>();

        if (player != null)
        {
            // Checkpoint 6 is the finish, so it needs no respawn point.
            Transform targetPoint = checkpointNumber == 6
                ? null
                : (respawnPoint != null ? respawnPoint : transform);

            player.SetCheckpoint(checkpointNumber, targetPoint);

            if (checkpointNumber == 6)
                HasWon = true;
        }
    }
}
