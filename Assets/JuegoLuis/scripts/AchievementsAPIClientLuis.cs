using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

public class AchievementsAPIClientLuis : MonoBehaviour
{
    public static AchievementsAPIClientLuis Instance;

    [System.Serializable]
    public class SpriteEntry
    {
        public string imageKey;
        public Sprite sprite;
    }

    [SerializeField] private SpriteEntry[] spriteEntries;

    public List<AchievementLuis> Achievements { get; private set; } = new List<AchievementLuis>();
    private Dictionary<string, Sprite> spriteByKey = new Dictionary<string, Sprite>();
    private HashSet<int> unlockedIds = new HashSet<int>();

    private const int GameId = 1;
    private const string BaseUrl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/gabriel";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        BuildSpriteIndex();
        StartCoroutine(FetchAchievements());
    }

    private void BuildSpriteIndex()
    {
        spriteByKey.Clear();
        if (spriteEntries == null) return;
        foreach (var entry in spriteEntries)
        {
            if (!string.IsNullOrEmpty(entry.imageKey) && entry.sprite != null)
                spriteByKey[entry.imageKey] = entry.sprite;
        }
    }

    public Sprite GetSprite(string imageKey)
    {
        if (string.IsNullOrEmpty(imageKey)) return null;
        spriteByKey.TryGetValue(imageKey, out Sprite s);
        return s;
    }

    public AchievementLuis FindByImageKey(string imageKey)
    {
        foreach (var a in Achievements)
            if (a.image_url == imageKey) return a;
        return null;
    }

    public IEnumerator EnsureLoaded()
    {
        if (Achievements == null || Achievements.Count == 0)
            yield return FetchAchievements();
    }

    IEnumerator FetchAchievements()
    {
        string url = BaseUrl + "/achievement/list/" + GameId;
        UnityWebRequest web = UnityWebRequest.Get(url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Error fetching achievements: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        try
        {
            Achievements = JsonConvert.DeserializeObject<List<AchievementLuis>>(web.downloadHandler.text);
        }
        catch (System.Exception e)
        {
            Debug.Log("Error parsing achievements JSON: " + e.Message);
            yield break;
        }

        Debug.Log("Achievements loaded from API: " + Achievements.Count);
    }

    public IEnumerator FetchUnlocked(int postulantId)
    {
        unlockedIds.Clear();

        string url = BaseUrl + "/achievement/" + postulantId + "/" + GameId;
        UnityWebRequest web = UnityWebRequest.Get(url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Error fetching unlocked: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        try
        {
            List<AchievementLuis> list = JsonConvert.DeserializeObject<List<AchievementLuis>>(web.downloadHandler.text);
            if (list != null)
                foreach (var a in list) unlockedIds.Add(a.achievement_id);
        }
        catch (System.Exception e)
        {
            Debug.Log("Error parsing unlocked JSON: " + e.Message);
        }
    }

    public void UnlockByKey(int postulantId, string imageKey)
    {
        AchievementLuis a = FindByImageKey(imageKey);
        if (a == null)
        {
            Debug.LogWarning("Achievement not found for key: " + imageKey);
            return;
        }
        if (unlockedIds.Contains(a.achievement_id))
            return;

        unlockedIds.Add(a.achievement_id);

        if (AchievementToastLuis.Instance != null)
            AchievementToastLuis.Instance.Enqueue(a);
        StartCoroutine(PostUnlock(postulantId, a.achievement_id));

        if (CoinsAPIClientLuis.Instance != null && a.points > 0)
            CoinsAPIClientLuis.Instance.SendCoins(postulantId, a.points, a.name);
    }

    IEnumerator PostUnlock(int postulantId, int achievementId)
    {
        string url = BaseUrl + "/achievement/" + postulantId + "/" + achievementId;

        UnityWebRequest web = new UnityWebRequest(url, "POST");
        web.uploadHandler = new UploadHandlerRaw(new byte[0]);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
            Debug.Log("Error unlocking achievement " + achievementId + ": " + web.error + " | " + web.downloadHandler.text);
        else
            Debug.Log("Unlock response (" + achievementId + "): " + web.downloadHandler.text);
    }
}
