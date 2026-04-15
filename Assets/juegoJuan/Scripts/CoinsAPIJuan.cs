using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// Este script es como un cliente que se encarga de hacer la llamada al endpoint.
// Lo puse en un GameObject vacio en mi escena del juego.
public class CoinsAPIJuan : MonoBehaviour
{
    // Singleton para que cualquier otro script pueda usar CoinsAPIJuan.Instance.
    public static CoinsAPIJuan Instance { get; private set; }

    // Aqui en mi archivo de Flask tengo la ruta /coins/add.
    private const string ApiUrl = "http://127.0.0.1:5050/coins/add";

    // El postulant_id es el ID del usuario al que se le suman las monedas.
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

    // Este metodo lo llaman desde otros scripts al final del nivel para mandar las monedas.
    public void PostCoins(int amount, string reason)
    {
        StartCoroutine(PostCoinsCoroutine(amount, reason));
    }

    IEnumerator PostCoinsCoroutine(int amount, string reason)
    {
        // Aqui armo el JSON con los tres campos que pide el endpoint: postulant_id, coins y reason.
        string json = $"{{\"postulant_id\":{postulantId},\"coins\":{amount},\"reason\":\"{reason}\"}}";
        byte[] body = Encoding.UTF8.GetBytes(json);

        // Lo mando con UnityWebRequest usando el metodo HTTP PUT.
        using UnityWebRequest request = new UnityWebRequest(ApiUrl, "PUT");
        UploadHandlerRaw uploader = new UploadHandlerRaw(body);
        uploader.contentType = "application/json";
        request.uploadHandler = uploader;
        request.downloadHandler = new DownloadHandlerBuffer();

        // Header de Content-Type para que Flask sepa que lo que mando es JSON.
        request.SetRequestHeader("Content-Type", "application/json");

        // ForceAcceptAllJuan hace que Unity acepte el certificado del servidor aunque no sea oficial.
        request.certificateHandler = new ForceAcceptAllJuan();

        // Mando la peticion y espero la respuesta.
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("[CoinsAPIJuan] Error posting coins: " + request.error);
        }
        else
        {
            // La API me responde con el total de monedas y lo veo en la consola de Unity.
            Debug.Log("[CoinsAPIJuan] Coins posted: " + request.downloadHandler.text);
        }
    }
}
