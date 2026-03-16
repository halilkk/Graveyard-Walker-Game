using UnityEngine;

public class MainController : MonoBehaviour
{


    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject infoMenu;

    private void Start()
    {
        settingsMenu.SetActive(false);
    }
    public void EnterGameScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void SettingsMenu()
    {
        settingsMenu.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void InfoMenu()
    {
        infoMenu.SetActive(true);
    }
}
