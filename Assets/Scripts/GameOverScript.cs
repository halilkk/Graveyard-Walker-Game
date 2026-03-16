using TMPro;
using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI endGameText;
    int totalCoin;
    float totalTime;

    GameManager gameManager;


    private void Start()
    {   gameManager = FindFirstObjectByType<GameManager>();
        totalCoin = gameManager.coin;
        totalTime = gameManager.finaltime;
        CalculateMinutes();
    }

    void CalculateMinutes()
    {
        int minutes = Mathf.FloorToInt(totalTime / 60f);
        int seconds = Mathf.FloorToInt(totalTime % 60f);
        endGameText.text = $"YOU HAVE COLLECTED {totalCoin} COINS \n IN {minutes} MINUTES AND {seconds} SECONDS";
    }
    public void BackToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
