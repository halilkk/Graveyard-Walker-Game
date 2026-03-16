using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    
    [SerializeField] AudioMixer audioMixer;

    GameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        GetComponentInChildren<Slider>().value = masterVolume;
        audioMixer.SetFloat("MasterVolume", masterVolume);
    }
    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", volume);
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void BackButtonGame()
    {
        gameManager.settingsBool = false;
    }

    public void BackButtonMenu()
    {
        gameObject.SetActive(false);
    }
    public void MainMenuButton()
    {
        SceneManager.LoadScene(0);
    }
}
