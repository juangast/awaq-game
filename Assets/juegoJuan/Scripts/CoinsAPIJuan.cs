using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;


public class CoinsAPIJuan : MonoBehaviour
{
    public static CoinsAPIJuan Instance { get; private set; }

    private const string ApiUrl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/juan/coins/add";
    [SerializeField] private int postulantId = 1;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetPostulantId(int id)
    {
        postulantId = id;
    }

    public void PostCoins(int amount, string reason)
    {
        StartCoroutine(PostCoinsCoroutine(amount, reason));
    }

    IEnumerator PostCoinsCoroutine(int amount, string reason)
    {
        
        string json = $"{{\"postulant_id\":{postulantId},\"amount\":{amount},\"reason\":\"Laberinto\"}}";
        byte[] body = Encoding.UTF8.GetBytes(json);

        using UnityWebRequest request = new UnityWebRequest(ApiUrl, "PUT");
        UploadHandlerRaw uploader = new UploadHandlerRaw(body);
        uploader.contentType = "application/json";
        request.uploadHandler = uploader;
        request.downloadHandler = new DownloadHandlerBuffer();

       
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("ngrok-skip-browser-warning", "true");


        request.certificateHandler = new ForceAcceptAllJuan();

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("[CoinsAPIJuan] Error posting coins: " + request.error);
        }
        else
        {
       
            Debug.Log("[CoinsAPIJuan] Coins posted: " + request.downloadHandler.text);
        }
    }
}
