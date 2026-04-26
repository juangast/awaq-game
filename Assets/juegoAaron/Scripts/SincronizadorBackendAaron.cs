using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

public class SincronizadorBackendAaron : MonoBehaviour
{
    public string urlAPI = "https://10.14.255.45:5001/coins/add";

    [System.Serializable]
    public class RecompensasPayload
    {
        public int postulant_id;
        public int coins;
        public string reason;
        public List<string> logros;
    }

    public void Sincronizar()
    {
        StartCoroutine(EnviarRecompensasCoroutine());
    }

    private IEnumerator EnviarRecompensasCoroutine()
    {
        RecompensasPayload payload = new RecompensasPayload();
        payload.postulant_id = 1; 
        payload.coins = AdministradorResultadoAaron.monedasGanadas;
        payload.reason = "Combate de Educación Recompensa";
        payload.logros = AdministradorResultadoAaron.logrosDesbloqueados;

        string json = JsonConvert.SerializeObject(payload);
        
        UnityWebRequest web = new UnityWebRequest(urlAPI, "PUT");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        web.uploadHandler = new UploadHandlerRaw(bodyRaw);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.certificateHandler = new ForceAcceptAllAaron();

        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error al sincronizar recompensas: " + web.error);
        }
        else
        {
            Debug.Log("Recompensas sincronizadas con éxito: " + web.downloadHandler.text);
        }
    }
}
