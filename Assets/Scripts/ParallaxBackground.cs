using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    
    private ParallaxElement[] parallaxElements;
    private Vector3 lastCameraPosition;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        lastCameraPosition = cameraTransform.position;
        parallaxElements = FindObjectsByType<ParallaxElement>(FindObjectsSortMode.None);
    }

    void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        
        if (deltaMovement == Vector3.zero) return; 

        int elementCount = parallaxElements.Length;
        for (int i = 0; i < elementCount; i++)
        {
            ParallaxElement element = parallaxElements[i];
            
            if (element == null || !element.gameObject.activeInHierarchy) continue;

            float multiplier = element.parallaxEffectMultiplier;
            
            element.transform.position += new Vector3(
                deltaMovement.x * multiplier, 
                deltaMovement.y * multiplier, 
                0
            );
        }

        lastCameraPosition = cameraTransform.position;
    }
}