using UnityEngine.UI;
using UnityEngine.Networking;
using Newtonsoft.Json;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class HttpAchievementService : IAchievementService {

    public async Task<List<Achievement>> GetAchievementList(){
        
        string JSONurl = "http://127.0.0.1:5001/achievements/list/2";
        UnityWebRequest request = UnityWebRequest.Get(JSONurl);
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
        
        string JSONurl = $"http://127.0.0.1:5001/achievements/{playerId}/2";
        UnityWebRequest request = UnityWebRequest.Get(JSONurl);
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
