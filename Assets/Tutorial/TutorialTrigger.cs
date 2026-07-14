using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public string messageToShow; 
    public TutorialTextManager textManager; 
    public GameObject delObject;
    public GameObject onObject;
    
    private bool hasTriggered = false; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true; 
            SoundManager.instance.PlaySFX("Check");
            textManager.PlayText(messageToShow); 
            
            delObject.SetActive(false);
            onObject.SetActive(true);
        }
    }
}