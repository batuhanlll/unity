using UnityEngine;

public class DuzYondeKosu : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float laneDistance = 3f;
    public float laneChangeSpeed = 10f;

    private int currentLane = 1;

    void Update()
    {
        // Sürekli ileri hareket
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // Şerit değiştirme input
        if (Input.GetKeyDown(KeyCode.D) && currentLane < 2)
            currentLane++;

        if (Input.GetKeyDown(KeyCode.A) && currentLane > 0)
            currentLane--;

        // Hedef X pozisyonu
        float targetX = (currentLane - 1) * laneDistance;

        // Yeni hedef pozisyon (Z ve Y korunur)
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        // Yumuşak şerit geçişi
        transform.position = Vector3.Lerp(transform.position, targetPosition, laneChangeSpeed * Time.deltaTime);
    }
}