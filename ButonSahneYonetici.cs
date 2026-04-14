using UnityEngine;
using UnityEngine.SceneManagement;

public class ButonSahneYonetici : MonoBehaviour
{
    public void btnOyna()   => SceneManager.LoadScene("sahneOyun");
    public void btnMenu()   => SceneManager.LoadScene("sahneMenu");
    public void btnAyarlar()=> SceneManager.LoadScene("sahneAyarlar");
    public void btnCikis()  => Application.Quit();
}