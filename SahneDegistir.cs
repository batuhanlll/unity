using UnityEngine;
using UnityEngine.SceneManagement;

public class SahneDegistir : MonoBehaviour
{
    public void BaslaMenu(int Mdeger)
    {
        if (Mdeger == 1)
            SceneManager.LoadScene("oyunSahne");   // Yeni yöntem önerilir
        else if (Mdeger == 0)
            Application.Quit();
    }
}