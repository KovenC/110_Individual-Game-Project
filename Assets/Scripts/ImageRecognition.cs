using UnityEngine;
using Vuforia;

public class ImageRecognition : MonoBehaviour
{
    private ObserverBehaviour observer;
    public ARManager arManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();

        observer.OnTargetStatusChanged += CheckTarget;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CheckTarget(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED)
        {
            Debug.Log("Image recognized!");

            arManager.ChangeCharacter(behaviour.TargetName);
        }
    }

    void OnDestroy()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -= CheckTarget;
        }
    }
}
