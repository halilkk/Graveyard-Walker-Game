using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SoulBarScript : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Image soulBarImage;
    public float soulAmount;
    public float maxSoulAmount = 100f;

    GameManager gameManager;
    LevelGenerator levelGenerator;

    private void Start()
    {
        levelGenerator = Object.FindFirstObjectByType<LevelGenerator>();  
        gameManager = Object.FindFirstObjectByType<GameManager>();
        soulAmount = 90f;
    }

    private void Update()
    {
        SoulConsume();
        GameOver();
    }

    void SoulConsume()
    {
        if(levelGenerator.chunkSpeed < 10f)
        {
            soulAmount -= Time.deltaTime * 2;
            UpdateBar();
        }
        else
        {
            soulAmount -= Time.deltaTime * 4;
            UpdateBar();
        }
    }

    void UpdateBar()
    {
        soulBarImage.fillAmount = soulAmount / 100f;
    }

    public void SoulCollected()
    {
        soulAmount = 90f;
        UpdateBar();
    }

    public void SoulDecrease(float decAmount)
    {
        soulAmount -= decAmount;
    }

    void GameOver()
    {
        if(soulAmount <= 0)
        {
            gameManager.GameOver();
            Time.timeScale = 0.1f;
            StartCoroutine(levelGenerator.EndGame(1f));
            animator.SetBool("isDead", true);
        }
    }
}
