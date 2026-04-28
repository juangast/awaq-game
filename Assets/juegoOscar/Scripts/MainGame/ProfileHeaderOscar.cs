using UnityEngine;
using UnityEngine.UI;

public class ProfileHeaderOscar : MonoBehaviour
{
    [SerializeField] private Image catImage;
    [SerializeField] private SkinEntryLuis[] skinMap;
    [SerializeField] private Sprite defaultSkin;

    private void Start()
    {
        if (catImage != null)
            catImage.sprite = ResolveSkin(PlayerPrefs.GetString("SkinUrl", ""));
    }

    private Sprite ResolveSkin(string url)
    {
        if (string.IsNullOrEmpty(url)) return defaultSkin;

        string name = System.IO.Path.GetFileNameWithoutExtension(url);
        if (skinMap != null)
        {
            foreach (var entry in skinMap)
                if (entry != null && entry.apiName == name && entry.sprite != null)
                    return entry.sprite;
        }
        return defaultSkin;
    }
}
