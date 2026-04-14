using UnityEngine;

public class TagliObjeSil : MonoBehaviour
{
    [Header("Silinecek Tag")]
    public string hedefTag = "Enemy";   // Unity Inspector'dan değiştir

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(hedefTag))
        {
            Destroy(collision.gameObject);
        }
    }
}