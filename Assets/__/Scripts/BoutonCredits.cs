using UnityEngine;
using UnityEngine.SceneManagement;

public class BoutonCredits : MonoBehaviour
{
    public string nomDeLaScene = "Crédits"; // Nom exact ☝️


    public void ChangeLaScene()
    {
        SceneManager.LoadScene(nomDeLaScene);
    }
}

