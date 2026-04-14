using UnityEngine;
using UnityEngine.UI;

public class SkorManager : MonoBehaviour
{
    public static SkorManager instance;

    public int score = 0;
    public Text scoreText;

    void Awake()
    {
        instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Skor: " + score;
    }
}