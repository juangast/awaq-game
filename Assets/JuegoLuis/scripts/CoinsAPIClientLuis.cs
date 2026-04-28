using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Text;

public class CoinsAPIClientLuis : MonoBehaviour
{
    static public CoinsAPIClientLuis Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void SendCoins(int postulantId, int coins)
    {
        StartCoroutine(PutCoins(postulantId, coins, "Fuga Salvaje"));
    }

    public void SendCoins(int postulantId, int coins, string reason)
    {
        string JSONUrl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/luis/coins/add";
        StartCoroutine(PutCoins(postulantId, coins, reason));
    }

    IEnumerator PutCoins(int postulantId, int coins, string reason)
    {
        string JSONUrl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/luis/coins/add";

        CoinsPayload payload = new CoinsPayload
        {
            postulant_id = postulantId,
            coins = coins,
            reason = reason
        };
        string jsonBody = JsonConvert.SerializeObject(payload);
        byte[] body = Encoding.UTF8.GetBytes(jsonBody);

        UnityWebRequest web = new UnityWebRequest(JSONUrl, "PUT");
        web.uploadHandler = new UploadHandlerRaw(body);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            UnityEngine.Debug.Log("Error API: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        CoinsResponse response = JsonConvert.DeserializeObject<CoinsResponse>(web.downloadHandler.text);
        if (response.success != 1)
            UnityEngine.Debug.Log("Coins not added: " + response.error);
        else
            UnityEngine.Debug.Log("Coins added. Total: " + response.total_coins);
    }
}

