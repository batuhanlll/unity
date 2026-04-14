using UnityEngine;

public class TopHareketi : MonoBehaviour
{
    public float hareketHizi = 500f;
    public float ziplamaGucu = 5f;

    private Rigidbody rb;
    private bool yerdeMi = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float h = 0;
        float v = 0;

        if (Input.GetKey(KeyCode.A)) h = -1;
        if (Input.GetKey(KeyCode.D)) h = 1;
        if (Input.GetKey(KeyCode.W)) v = 1;
        if (Input.GetKey(KeyCode.S)) v = -1;

        Vector3 hareket = new Vector3(h * hareketHizi * Time.deltaTime, rb.velocity.y, v * hareketHizi * Time.deltaTime);
        rb.velocity = hareket;

        if (Input.GetKeyDown(KeyCode.Space) && yerdeMi)
        {
            rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
            yerdeMi = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("zemin"))
            yerdeMi = true;
    }
}