using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
   public Animator animator;
   public RuntimeAnimatorController[] powerUpControllers;
   public int currentPowerUp = 0;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangePowerUp(0);
            Debug.Log("original key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangePowerUp(1);
            Debug.Log("erase key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ChangePowerUp(2);
            Debug.Log("float key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ChangePowerUp(3);
            Debug.Log("cut key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ChangePowerUp(4);
            Debug.Log("small key pressed");
        }
    }
    public void ChangePowerUp(int index)
    {
        currentPowerUp = index;

        animator.runtimeAnimatorController = powerUpControllers[currentPowerUp];

    }

}
