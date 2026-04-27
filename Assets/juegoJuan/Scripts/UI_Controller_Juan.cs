using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController_Juan : MonoBehaviour
{
    public TextMeshProUGUI keysText;
    public TextMeshProUGUI coinsText;
    public Sprite fullLives;
    public Sprite spendLives;
    public Image[] livesImage;

    private int lives = 3;
    private int keys = 0;
    private int coins = 0;

    private int runCoinsCollected = 0;
    private int runKeysEarned = 0;
    private int runEnemiesKilled = 0;

    void Start()
    {
        UpdateKeysUI();
        UpdateCoinsUI();
    }

    public void LoseLife()
    {
        if (lives <= 0) return;

        lives--;

        if(livesImage.Length > lives)
        {
            livesImage[lives].sprite = spendLives;
        }

        if (lives <= 0)
        {
            SaveRunStatsToPrefs();
            PostTotalCoins("juegoJuan_death");
            SceneManager.LoadScene("EndSceneJuan");
        }
    }

    public void AddEnemyKill()
    {
        runEnemiesKilled++;
    }

    public void SaveRunStatsToPrefs()
    {
        PlayerPrefs.SetInt("JuanRunCoins", runCoinsCollected);
        PlayerPrefs.SetInt("JuanRunKeys", runKeysEarned);
        PlayerPrefs.SetInt("JuanRunEnemiesKilled", runEnemiesKilled);
        PlayerPrefs.SetInt("JuanRunLives", lives);
        PlayerPrefs.Save();
    }

    public int GetLives()
    {
        return lives;
    }

    public void AddKey(int amount = 1)
    {
        keys += amount;
        runKeysEarned += amount;
        UpdateKeysUI();
    }

    void UpdateKeysUI()
    {
        if (keysText != null)
        {
            keysText.text = keys.ToString();
        }
    }

    public bool UseKey()
    {
        if (keys > 0)
        {
            keys--;
            UpdateKeysUI();
            return true;
        }
        return false;
    }

    public int GetKeys()
    {
        return keys;
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        runCoinsCollected += amount;
        UpdateCoinsUI();
    }

    public void PostTotalCoins(string reason)
    {
        if (coins <= 0) return;
        if (CoinsAPIJuan.Instance == null) return;

        CoinsAPIJuan.Instance.PostCoins(coins, reason);
        coins = 0;
        UpdateCoinsUI();
    }

    void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text = coins.ToString();
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MenuJuan");
    }
}