using UnityEngine;

public class HedefTakip : MonoBehaviour
{
    public Transform hedef;
    public float takipHizi = 2f;

    void Update()
    {
        if (hedef != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, hedef.position, takipHizi * Time.deltaTime);
        }
    }
}