using UnityEngine;
using Vuforia;

public class ARManager : MonoBehaviour
{
    public SpriteRenderer character;
    public CharacterForm currentForm = CharacterForm.Original;
    public Sprite[] characterSprites;
    public enum CharacterForm
    {
        Original,
        Small,
        Cut,
        Erase,
        Float
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeCharacter(string targetName)
    {
        Debug.Log("Changing character to: " + targetName);

        switch (targetName)
        {
            case "reset":
                currentForm = CharacterForm.Original;
                break;

            case "blue":
                currentForm = CharacterForm.Small;
                break;

            case "red":
                currentForm = CharacterForm.Cut;
                break;

            case "green":
                currentForm = CharacterForm.Erase;
                break;

            case "yellow":
                currentForm = CharacterForm.Float;
                break;

            default:
                return;

        }

        character.sprite = characterSprites[(int)currentForm];
    }
}
