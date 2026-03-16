using TMPro;
using TMPro.Examples;
using UnityEditor;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{

    [SerializeField] Animator animator;
    [SerializeField] float stumbleDuration = 1f;
    [SerializeField] float stumbleSpeedReduction = (-0);
    [SerializeField] ParticleSystem crushEffect;


    LevelGenerator levelGenerator;
    CinemachineScript ImpulseSource;
    SoulBarScript soulBar;

    private void Start()
    {
        soulBar = FindFirstObjectByType<SoulBarScript>();
        ImpulseSource = FindFirstObjectByType<CinemachineScript>();
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
        animator.SetFloat("runMult", 0.8f);
    }

    float stumbleTimer = 0f;

    void Update()
    {
        stumbleTimer += Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            if (stumbleTimer < stumbleDuration) return;

            levelGenerator.ChangeSpeed(stumbleSpeedReduction);
            animator.SetTrigger("Stumble");
            stumbleTimer = 0f;

            StartCoroutine(levelGenerator.ObstacleHit(0.3f));
            soulBar.SoulDecrease(5f);
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (!(stumbleTimer < stumbleDuration))
            {
                levelGenerator.ChangeSpeed(stumbleSpeedReduction);
                animator.SetTrigger("Hit");

                StartCoroutine(levelGenerator.ObstacleHit(1.2f));
            }

            ParticleSystem CrushEffect = Instantiate(crushEffect, collision.transform.position, Quaternion.identity);
            CrushEffect.Play();
            Destroy(CrushEffect.gameObject, 2f);
            Destroy(collision.gameObject);
            ImpulseSource.Shake(2f);

            soulBar.SoulDecrease(5f);

            stumbleTimer = 0f;
        }
    }
    
}
