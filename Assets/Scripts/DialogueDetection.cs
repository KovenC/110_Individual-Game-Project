using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class DialogueDetection : MonoBehaviour
{
    [SerializeField] Tilemap interactionTilemap;

    IsoMovement movementScript;

    Vector2 facingDirection = Vector2.down;
    bool inDialogue = false;

    private void Awake()
    {
        movementScript = GetComponent<IsoMovement>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (inDialogue)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                EndDialogue();
            }

            return;
        }

        // Track the last direction pressed
        if (Keyboard.current.leftArrowKey.isPressed)
            facingDirection = Vector2.left;

        if (Keyboard.current.rightArrowKey.isPressed)
            facingDirection = Vector2.right;

        if (Keyboard.current.upArrowKey.isPressed)
            facingDirection = Vector2.up;

        if (Keyboard.current.downArrowKey.isPressed)
            facingDirection = Vector2.down;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CheckForDialogue();
        }
    }

    private void CheckForDialogue()
    {
        Vector3Int playerCell = interactionTilemap.WorldToCell(transform.position);

        Vector3Int directionCell = new Vector3Int(
            Mathf.RoundToInt(facingDirection.x),
            Mathf.RoundToInt(facingDirection.y),
            0
        );

        Vector3Int targetCell = playerCell + directionCell;

        TileBase tile = interactionTilemap.GetTile(targetCell);

        if (tile is ScriptableTile customTile && customTile.IsInteractable)
        {
            inDialogue = true;
            movementScript.SetControlsEnabled(false);

            customTile.Dialogue();
        }
    }

    public void EndDialogue()
    {
        inDialogue = false;
        movementScript.SetControlsEnabled(true);
    }
}
