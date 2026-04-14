using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GeriSayim : MonoBehaviour
{
    public Text countdownText;
    public MonoBehaviour runnerScript;   // Koşma scriptini buraya sürükle

    void Start()
    {
        if (runnerScript != null)
            runnerScript.enabled = false;

        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "GO!";
        if (runnerScript != null)
            runnerScript.enabled = true;

        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);
    }
}