using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerfilJugadorAaron : MonoBehaviour
{
    [SerializeField] private TMP_Text textoUsuario;
    [SerializeField] private Image imagenSkin;
    [SerializeField] private SkinEntryLuis[] mapaSkins;
    [SerializeField] private Sprite skinPorDefecto;

    private void Start()
    {
        if (textoUsuario != null)
            textoUsuario.text = PlayerPrefs.GetString("Username", "Jugador");

        if (imagenSkin != null)
            imagenSkin.sprite = ObtenerSkin(PlayerPrefs.GetString("SkinUrl", ""));
    }

    private Sprite ObtenerSkin(string url)
    {
        if (string.IsNullOrEmpty(url)) return skinPorDefecto;

        string nombre = System.IO.Path.GetFileNameWithoutExtension(url);
        if (mapaSkins != null)
        {
            foreach (var entry in mapaSkins)
                if (entry != null && entry.apiName == nombre && entry.sprite != null)
                    return entry.sprite;
        }
        return skinPorDefecto;
    }
}
