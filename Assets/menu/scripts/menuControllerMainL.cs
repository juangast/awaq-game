using UnityEngine;
using UnityEngine.SceneManagement;

public class menuControllerMainL : MonoBehaviour
{
    public void FugaSalvaje()
    {
        SceneManager.LoadScene("StartSceneLuis");
    }

    public void Laberinto()
    {
        // TODO: implement
    }

    public void CombatePorEducacion()
    {
        SceneManager.LoadScene("menuAaron");
    }
}
