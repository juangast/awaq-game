using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

public class AchievementsAPIClientJuan : MonoBehaviour
{
    public static AchievementsAPIClientJuan Instance;

    [System.Serializable]
    public class SpriteEntry
    {
        public string imageKey;
        public Sprite sprite;
    }

    [SerializeField] private SpriteEntry[] spriteEntries;

    public List<AchievementJuan> Achievements { get; private set; } = new List<AchievementJuan>();
    private Dictionary<string, Sprite> spriteByKey = new Dictionary<string, Sprite>();
    private HashSet<int> unlockedIds = new HashSet<int>();

    private const int GameId = 5;
    private const string BaseUrl = "https://aposporic-lelah-microclimatic.ngrok-free.dev/luis";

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
                spriteByKey[StripExt(entry.imageKey)] = entry.sprite;
        }
    }

    public Sprite GetSprite(string imageKey)
    {
        if (string.IsNullOrEmpty(imageKey)) return null;
        spriteByKey.TryGetValue(StripExt(imageKey), out Sprite s);
        return s;
    }

    public AchievementJuan FindByImageKey(string imageKey)
    {
        string needle = StripExt(imageKey);
        foreach (var a in Achievements)
            if (StripExt(a.image_url) == needle) return a;
        return null;
    }

    private static string StripExt(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        int dot = s.LastIndexOf('.');
        return dot > 0 ? s.Substring(0, dot) : s;
    }

    IEnumerator FetchAchievements()
    {
        string url = BaseUrl + "/achievement/list/" + GameId;
        UnityWebRequest web = UnityWebRequest.Get(url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllJuan();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Error fetching achievements: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        try
        {
            Achievements = JsonConvert.DeserializeObject<List<AchievementJuan>>(web.downloadHandler.text);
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
        string url = BaseUrl + "/achievement/" + postulantId + "/" + GameId;
        UnityWebRequest web = UnityWebRequest.Get(url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllJuan();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Error fetching unlocked: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        try
        {
            List<AchievementJuan> list = JsonConvert.DeserializeObject<List<AchievementJuan>>(web.downloadHandler.text);
            unlockedIds.Clear();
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
        AchievementJuan a = FindByImageKey(imageKey);
        if (a == null)
        {
            Debug.LogWarning("Achievement not found for key: " + imageKey);
            return;
        }
        if (unlockedIds.Contains(a.achievement_id))
            return;

        unlockedIds.Add(a.achievement_id);

        if (AchievementToastJuan.Instance != null)
            AchievementToastJuan.Instance.Enqueue(a);
        StartCoroutine(PostUnlock(postulantId, a.achievement_id));

        if (CoinsAPIJuan.Instance != null && a.points > 0)
            CoinsAPIJuan.Instance.PostCoins(a.points, a.name);
    }

    IEnumerator PostUnlock(int postulantId, int achievementId)
    {
        string url = BaseUrl + "/achievement/" + postulantId + "/" + achievementId;

        UnityWebRequest web = new UnityWebRequest(url, "POST");
        web.uploadHandler = new UploadHandlerRaw(new byte[0]);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllJuan();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
            Debug.Log("Error unlocking achievement " + achievementId + ": " + web.error + " | " + web.downloadHandler.text);
        else
            Debug.Log("Unlock response (" + achievementId + "): " + web.downloadHandler.text);
    }
}
