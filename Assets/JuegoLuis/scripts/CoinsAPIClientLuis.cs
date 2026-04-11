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
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void SendCoins(int postulantId, int coins)
    {
        StartCoroutine(PutCoins(postulantId, coins));
    }

    IEnumerator PutCoins(int postulantId, int coins)
    {
        string JSONUrl = "https://10.22.165.215:2367/coins/add";

        CoinsPayload payload = new CoinsPayload
        {
            postulant_id = postulantId,
            coins = coins,
            reason = "Fuga Salvaje"
        };
        string jsonBody = JsonConvert.SerializeObject(payload);
        byte[] body = Encoding.UTF8.GetBytes(jsonBody);

        UnityWebRequest web = new UnityWebRequest(JSONUrl, "PUT");
        web.uploadHandler = new UploadHandlerRaw(body);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
            UnityEngine.Debug.Log("Error API: " + web.error);
        else
            UnityEngine.Debug.Log("Coins added: " + web.downloadHandler.text);
    }
}

public class CoinsPayload
{
    public int postulant_id { get; set; }
    public int coins { get; set; }
    public string reason { get; set; }
}
