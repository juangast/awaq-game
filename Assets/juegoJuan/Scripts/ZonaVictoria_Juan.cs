using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaVictoria_Juan : MonoBehaviour
{
    [SerializeField] private UIController_Juan uiController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (uiController != null)
            {
                uiController.SaveRunStatsToPrefs();
                uiController.PostTotalCoins("juegoJuan_victory");
            }
            SceneManager.LoadScene("VictoriaSceneJuan");
        }
    }
}
