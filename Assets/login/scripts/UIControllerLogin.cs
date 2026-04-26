using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIControllerLogin : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameField;
    [SerializeField] private TMP_InputField passwordField;
    [SerializeField] private Button loginButton;
    [SerializeField] private TMP_Text errorLabel;
    [SerializeField] private APIClientLogin apiClient;
    [SerializeField] private string mainMenuSceneName = "MenuTresJuegos";

    private int authenticatedId;
    private string typedUsername;

    private void Start()
    {
        if (errorLabel != null) errorLabel.gameObject.SetActive(false);
        loginButton.onClick.AddListener(OnLoginClicked);
    }

    private void OnLoginClicked()
    {
        string user = usernameField.text;
        string pass = passwordField.text;

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            ShowError("Completa ambos campos");
            return;
        }

        HideError();
        loginButton.interactable = false;
        typedUsername = user;
        apiClient.Login(user, pass, OnLoginResult, OnNetworkError);
    }

    private void OnLoginResult(int id)
    {
        if (id == -1)
        {
            ShowError("Usuario o contraseña incorrectos");
            loginButton.interactable = true;
            return;
        }

        authenticatedId = id;
        apiClient.FetchSkin(id, OnSkinResult, OnSkinError);
    }

    private void OnSkinResult(PostulantSkinResponse resp)
    {
        PlayerPrefs.SetInt("PostulantId", authenticatedId);
        PlayerPrefs.SetString("Username", resp.username ?? typedUsername);
        PlayerPrefs.SetString("SkinUrl", resp.image_url ?? "");
        PlayerPrefs.Save();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnSkinError(string msg)
    {
        Debug.LogWarning("Skin fetch failed, proceeding without skin: " + msg);
        PlayerPrefs.SetInt("PostulantId", authenticatedId);
        PlayerPrefs.SetString("Username", typedUsername);
        PlayerPrefs.SetString("SkinUrl", "");
        PlayerPrefs.Save();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnNetworkError(string msg)
    {
        Debug.LogWarning("Login network error: " + msg);
        ShowError("No se pudo conectar al servidor");
        loginButton.interactable = true;
    }

    private void ShowError(string msg)
    {
        if (errorLabel == null) return;
        errorLabel.text = msg;
        errorLabel.gameObject.SetActive(true);
    }

    private void HideError()
    {
        if (errorLabel == null) return;
        errorLabel.gameObject.SetActive(false);
    }
}
