using UnityEngine;

public class CarpismaReset : MonoBehaviour
{
    private void OnCollisionEnter(Collision obje)
    {
        if (obje.gameObject.CompareTag("player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}