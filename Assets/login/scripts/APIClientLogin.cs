using System;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class APIClientLogin : MonoBehaviour
{
    private const string LoginUrl = "https://10.14.255.45:5004/login";
    private const string SkinUrlBase = "https://10.14.255.45:5000/postulant/skin/";

    public void Login(string username, string password, Action<int> onResult, Action<string> onError)
    {
        StartCoroutine(LoginCoroutine(username, password, onResult, onError));
    }

    public void FetchSkin(int postulantId, Action<PostulantSkinResponse> onResult, Action<string> onError)
    {
        StartCoroutine(FetchSkinCoroutine(postulantId, onResult, onError));
    }

    IEnumerator LoginCoroutine(string username, string password, Action<int> onResult, Action<string> onError)
    {
        LoginRequest payload = new LoginRequest { username = username, password = password };
        byte[] body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload));

        UnityWebRequest web = new UnityWebRequest(LoginUrl, "POST");
        web.uploadHandler = new UploadHandlerRaw(body);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Login API error: " + web.error + " | " + web.downloadHandler.text);
            onError?.Invoke(web.error);
            yield break;
        }

        LoginResponse response;
        try
        {
            response = JsonConvert.DeserializeObject<LoginResponse>(web.downloadHandler.text);
        }
        catch (Exception e)
        {
            Debug.Log("Login parse error: " + e.Message);
            onError?.Invoke("Respuesta inválida del servidor");
            yield break;
        }

        onResult?.Invoke(response.IdUsuario);
    }

    IEnumerator FetchSkinCoroutine(int postulantId, Action<PostulantSkinResponse> onResult, Action<string> onError)
    {
        UnityWebRequest web = UnityWebRequest.Get(SkinUrlBase + postulantId);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Skin API error: " + web.error + " | " + web.downloadHandler.text);
            onError?.Invoke(web.error);
            yield break;
        }

        PostulantSkinResponse response;
        try
        {
            response = JsonConvert.DeserializeObject<PostulantSkinResponse>(web.downloadHandler.text);
        }
        catch (Exception e)
        {
            Debug.Log("Skin parse error: " + e.Message);
            onError?.Invoke("Respuesta inválida del servidor");
            yield break;
        }

        if (!string.IsNullOrEmpty(response.error))
        {
            onError?.Invoke(response.error);
            yield break;
        }

        onResult?.Invoke(response);
    }
}
