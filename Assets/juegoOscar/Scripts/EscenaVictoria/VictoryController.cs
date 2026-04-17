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

    void Start()
    {
        int monedas =  Mathf.FloorToInt(PlayerPrefs.GetInt("PuntosRescateAnimal",0) / 10);
        textoMonedas.text = $"Ganaste {monedas} monedas";

        if (!PlayerPrefs.HasKey("CoinsEnviadas"))
        {
            //StartCoroutine(PutCoins(1, monedas));
            PlayerPrefs.SetInt("CoinsEnviadas", 1);
        }
        else
        {
            Debug.Log("Request no hecha");
        }
    }

    IEnumerator PutCoins(int _id, int _coins)
    {
        string JSONurl = "https://127.0.0.1:2367/coins/add";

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
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();

        if (web.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Respuesta: " + web.downloadHandler.text);
        }
        else
        {
            Debug.LogError("Error: " + web.error);
        }
    }
}
