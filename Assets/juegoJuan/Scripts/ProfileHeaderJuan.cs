using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileHeaderJuan : MonoBehaviour
{
    [SerializeField] private TMP_Text usernameLabel;
    [SerializeField] private Image catImage;
    [SerializeField] private SkinEntryJuan[] skinMap;

    private void Start()
    {
        if (usernameLabel != null)
            usernameLabel.text = PlayerPrefs.GetString("Username", "");

        if (catImage != null)
        {
            Sprite skin = ResolveSkin(PlayerPrefs.GetString("SkinUrl", ""));
            if (skin != null)
            {
                catImage.sprite = skin;
                catImage.color = Color.white;
            }
            else
            {
                catImage.sprite = null;
                catImage.color = new Color(1, 1, 1, 0);
            }
        }
    }

    private Sprite ResolveSkin(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;

        string name = System.IO.Path.GetFileNameWithoutExtension(url);
        if (skinMap != null)
        {
            foreach (var entry in skinMap)
                if (entry != null && entry.apiName == name && entry.sprite != null)
                    return entry.sprite;
        }
        return null;
    }
}
