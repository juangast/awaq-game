using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

public class SincronizadorBackendAaron : MonoBehaviour
{
    public string urlCoins = "https://aposporic-lelah-microclimatic.ngrok-free.dev/aaron/coins/add";
    public string urlLogros = "https://aposporic-lelah-microclimatic.ngrok-free.dev/aaron/achievements/add";

    [System.Serializable]
    public class CoinsPayload
    {
        public int postulant_id;
        public int coins;
        public string reason;
    }

    [System.Serializable]
    public class LogrosPayload
    {
        public int postulant_id;
        public List<string> logros;
    }

    public void Sincronizar()
    {
        StartCoroutine(EnviarRecompensasCoroutine());
    }

    private IEnumerator EnviarRecompensasCoroutine()
    {
        int idActual = PlayerPrefs.GetInt("PostulantId", 1);

        if (AdministradorResultadoAaron.monedasGanadas > 0)
        {
            CoinsPayload coinsPayload = new CoinsPayload();
            coinsPayload.postulant_id = idActual;
            coinsPayload.coins = AdministradorResultadoAaron.monedasGanadas;
            coinsPayload.reason = "Combate de Educación Recompensa";

            string jsonCoins = JsonConvert.SerializeObject(coinsPayload);
            UnityWebRequest webCoins = new UnityWebRequest(urlCoins, "PUT");
            byte[] bodyCoins = Encoding.UTF8.GetBytes(jsonCoins);
            webCoins.uploadHandler = new UploadHandlerRaw(bodyCoins);
            webCoins.downloadHandler = new DownloadHandlerBuffer();
            webCoins.SetRequestHeader("Content-Type", "application/json");
            webCoins.SetRequestHeader("ngrok-skip-browser-warning", "true");
            webCoins.certificateHandler = new ForceAcceptAllAaron();

            yield return webCoins.SendWebRequest();

            if (webCoins.result != UnityWebRequest.Result.Success)
                Debug.LogError("Error al sincronizar monedas: " + webCoins.error);
            else
                Debug.Log("Monedas sincronizadas: " + webCoins.downloadHandler.text);
        }

        if (AdministradorResultadoAaron.logrosDesbloqueados != null && AdministradorResultadoAaron.logrosDesbloqueados.Count > 0)
        {
            LogrosPayload logrosPayload = new LogrosPayload();
            logrosPayload.postulant_id = idActual;
            logrosPayload.logros = AdministradorResultadoAaron.logrosDesbloqueados;

            string jsonLogros = JsonConvert.SerializeObject(logrosPayload);
            UnityWebRequest webLogros = new UnityWebRequest(urlLogros, "POST");
            byte[] bodyLogros = Encoding.UTF8.GetBytes(jsonLogros);
            webLogros.uploadHandler = new UploadHandlerRaw(bodyLogros);
            webLogros.downloadHandler = new DownloadHandlerBuffer();
            webLogros.SetRequestHeader("Content-Type", "application/json");
            webLogros.SetRequestHeader("ngrok-skip-browser-warning", "true");
            webLogros.certificateHandler = new ForceAcceptAllAaron();

            yield return webLogros.SendWebRequest();

            if (webLogros.result != UnityWebRequest.Result.Success)
                Debug.LogError("Error al sincronizar logros: " + webLogros.error);
            else
                Debug.Log("Logros sincronizados: " + webLogros.downloadHandler.text);
        }
    }
}
