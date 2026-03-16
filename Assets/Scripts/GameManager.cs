using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject SoulBar;
    [SerializeField] GameObject CoinPanel;
    [SerializeField] GameObject gameOverText;
    [SerializeField] GameObject SettingsMenu;
    [SerializeField] TextMeshProUGUI coinText;
    public GameObject AmazingScreen;

    float time = 0f;
    public float finaltime;
    float timecounter; 
    public int coin = 0;

    bool gameOver = false;

    public bool settingsBool = false;

    PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();

        SoulBar.SetActive(true);
        CoinPanel.SetActive(true);
        Time.timeScale = 1f;
        SettingsMenu.SetActive(false);
        gameOverText.SetActive(false);
    }
    private void Update()
    {
        if(gameOver) return;
        CalculateTime();
        TimeCounter();
        SettingsMenuControl();
    }

    private void TimeCounter()
    {
        timecounter += Time.deltaTime;

        if (timecounter >= 10f)
        {
            timecounter = 0;
            IncreaseSpeed();
        }
    }

    public float CalculateTime()
    {
        time += Time.deltaTime;
        return time;
    }

    public void CoinCollected()
    {
        coin++;
        PrintCoin();
    }

    void PrintCoin()
    {
        coinText.text = coin.ToString();
    }

    public void GameOver()
    {
        StartCoroutine(GameOverCoroutine());
        playerMovement.enabled = false;
    }

    private System.Collections.IEnumerator GameOverCoroutine()
    {
        yield return new WaitForSeconds(1f);
        gameOver = true;
        gameOverText.SetActive(true);
        SoulBar.SetActive(false);
        CoinPanel.SetActive(false);
        finaltime = CalculateTime();
        Time.timeScale = 0f;
    }

    void IncreaseSpeed()
    {
        LevelGenerator levelGenerator = FindFirstObjectByType<LevelGenerator>();
        levelGenerator.chunkSpeed += 1f;
    }

    void SettingsMenuControl()
    {
        if((Keyboard.current.escapeKey.wasPressedThisFrame))
        {
            settingsBool = !settingsBool;
        }

        if (settingsBool)
        {
            SettingsMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            SettingsMenu.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void OneinMillion()
    {
        gameOver = true;
        Time.timeScale = 0f;
        AmazingScreen.SetActive(true);
    }

    public void ContinueButton()
    {
        AmazingScreen.SetActive(false);
        gameOver = false;
    }

    public void MainMenuButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }


}
