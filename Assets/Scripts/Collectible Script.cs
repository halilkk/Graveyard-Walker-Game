using UnityEngine;

public class ColletibleScript : MonoBehaviour
{
    [SerializeField] ParticleSystem coinParticle;
    [SerializeField] AudioSource audioSource;

    GameManager gameManager;
    SoulBarScript soulBarScript;

    private void Start()
    {
        gameManager = Object.FindFirstObjectByType<GameManager>();
        soulBarScript = Object.FindFirstObjectByType<SoulBarScript>();
    }

    private void Update()
    {
        Rotate();
    }
    private void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(audioSource.clip, Vector3.zero);
        if (gameObject.CompareTag("Coin"))
        {
            if (other.CompareTag("Player"))
            {
                Destroy(gameObject);
                gameManager.CoinCollected();
            }
        }

        else if (gameObject.CompareTag("Soul"))
        {
            if (other.CompareTag("Player"))
            {
                Destroy(gameObject);
                soulBarScript.SoulCollected();
            }
        }
        Instantiate(coinParticle, transform.position, Quaternion.identity).Play();
    }

    void Rotate()
    {
        transform.Rotate(0f, 50f * Time.deltaTime, 0f);
    }
}
