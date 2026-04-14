using UnityEngine;
using UnityEngine.SceneManagement;

public class YukseklikReset : MonoBehaviour
{
    public float resetYukseklik = -3f;

    void Update()
    {
        if (transform.position.y < resetYukseklik)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}