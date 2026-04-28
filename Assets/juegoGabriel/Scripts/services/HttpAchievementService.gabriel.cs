using UnityEngine.UI;
using UnityEngine.Networking;
using Newtonsoft.Json;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class HttpAchievementService : IAchievementService {

    public async Task<Sprite> DownloadImage(string path){
    
        string imageUrl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel/img/{path}";

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(imageUrl);

        request.SetRequestHeader("ngrok-skip-browser-warning", "true");
        request.certificateHandler = new ForceAcceptAll();
        await request.SendWebRequest();

        if(request.result == UnityWebRequest.Result.Success){
           Texture2D texture = DownloadHandlerTexture.GetContent(request);
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
            
            return sprite;
        }
        else{
            Debug.LogError("Error downloading image: " + request.error);
            return null;
        }
    }

    public async Task<List<Achievement>> GetAchievementList(){
        
        string JSONurl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel/achievement/list/2";
        UnityWebRequest request = UnityWebRequest.Get(JSONurl);
        request.SetRequestHeader("ngrok-skip-browser-warning", "true");
        request.certificateHandler = new ForceAcceptAll();
        await request.SendWebRequest();

         if(request.result != UnityWebRequest.Result.Success){
            Debug.LogError("Error fetching JSON: " + request.error);
            return new List<Achievement>();
        }
        else{
            List<Achievement> achievements = JsonConvert.DeserializeObject<List<Achievement>>(request.downloadHandler.text);
            return achievements;
        }
    }
    public async Task<List<Achievement>> GetPlayerAchievements(int playerId){
        
        int postulant_id = PlayerPrefs.GetInt("PostulantId", 1);
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel/achievement/{postulant_id}/2";
        UnityWebRequest request = UnityWebRequest.Get(JSONurl);
        request.SetRequestHeader("ngrok-skip-browser-warning", "true");
        request.certificateHandler = new ForceAcceptAll();
        await request.SendWebRequest();

         if(request.result != UnityWebRequest.Result.Success){
            Debug.LogError("Error fetching JSON: " + request.error);
            return new List<Achievement>();
        }
        else{
            List<Achievement> achievements = JsonConvert.DeserializeObject<List<Achievement>>(request.downloadHandler.text);
            return achievements;
        }
    }

    public async Task<bool> UnlockAchievement(int playerId){        
        return true;
    }

}
