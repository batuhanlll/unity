using UnityEngine;

public class NesneDondur : MonoBehaviour
{
    public float donmeHizi = 150f;

    void Update()
    {
        transform.Rotate(0, donmeHizi * Time.deltaTime, 0);
    }
}