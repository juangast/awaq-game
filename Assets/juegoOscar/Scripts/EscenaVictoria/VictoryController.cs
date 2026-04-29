using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Text;
using TMPro;

public class VictoryController : MonoBehaviour
{
    public TextMeshProUGUI textoMonedas;

    public AudioSource audioSource;

    void Start()
    {
        MusicManager.instance.StopAudio();

        audioSource.Play();
        
        int monedas =  Mathf.FloorToInt(PlayerPrefs.GetInt("PuntosRescateAnimal",0) / 10);
        textoMonedas.text = $"Ganaste {monedas} monedas";

        PlayerPrefs.DeleteKey("VendasFinished");
        PlayerPrefs.DeleteKey("EsponjaFinished");
        PlayerPrefs.DeleteKey("RociadorFinished");
        PlayerPrefs.DeleteKey("MedicinaFinished");
        PlayerPrefs.DeleteKey("ANIMAL_VIDA");

        StartCoroutine(PutCoins(PlayerPrefs.GetInt("PostulantId",1), monedas));

        StartCoroutine(UnlockAchievement(PlayerPrefs.GetInt("PostulantId",1)));
    }

    IEnumerator PutCoins(int _id, int _coins)
    {
        string JSONurl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/luis/coins/add";

        var data = new CoinRescateAnimal
        {
            postulant_id = _id,
            coins = _coins,
            reason = "Rescate Animal"
        };

        string json = JsonUtility.ToJson(data);
        Debug.Log(json);

        UnityWebRequest web = UnityWebRequest.Put(JSONurl, json);
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }

    IEnumerator UnlockAchievement(int _id)
    {
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel/achievement/{_id}/1";

        UnityWebRequest web = UnityWebRequest.PostWwwForm(JSONurl, "");
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }
}