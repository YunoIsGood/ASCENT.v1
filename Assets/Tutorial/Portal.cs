using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
   public void OnTriggerEnter2D(Collider2D other) 
   {
        Loading.Instance.CloseAndLoadScene("Story");
   }
}
