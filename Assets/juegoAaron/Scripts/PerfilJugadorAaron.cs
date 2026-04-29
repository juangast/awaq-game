using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerfilJugadorAaron : MonoBehaviour
{
    [SerializeField] private TMP_Text textoUsuario;
    [SerializeField] private Image imagenSkin;
    [SerializeField] private SkinEntryLuis[] mapaSkins;

    private void Start()
    {
        if (textoUsuario != null)
            textoUsuario.text = PlayerPrefs.GetString("Username", "Jugador");

        if (imagenSkin != null)
        {
            Sprite skin = ObtenerSkin(PlayerPrefs.GetString("SkinUrl", ""));
            if (skin != null)
            {
                imagenSkin.sprite = skin;
                imagenSkin.color = Color.white;
            }
            else
            {
                imagenSkin.sprite = null;
                imagenSkin.color = new Color(1, 1, 1, 0);
            }
        }
    }

    private Sprite ObtenerSkin(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;

        string nombre = System.IO.Path.GetFileNameWithoutExtension(url);
        if (mapaSkins != null)
        {
            foreach (var entry in mapaSkins)
                if (entry != null && entry.apiName == nombre && entry.sprite != null)
                    return entry.sprite;
        }
        return null;
    }
}
