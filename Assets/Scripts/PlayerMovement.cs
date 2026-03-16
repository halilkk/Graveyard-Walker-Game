using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Vector2 movement;
    public float speed = 5f;
    public Rigidbody rb;
    public float Clampx = 1f;
    public float Clampz = 1f;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip stepAudio;

    LevelGenerator levelGenerator;
    private float timer;
    public float baseStepInterval = 0.5f; // Temel adım aralığı (saniye)

    private void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();   
    }

    private void FixedUpdate()
    {
        MovePosition();
        SetStepSound();
    }


    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    void MovePosition()
    {
        Vector3 currentPosition = rb.position;
        Vector3 moveDirection = new Vector3(movement.x, 0f, movement.y);
        Vector3 newPosition = currentPosition + moveDirection * Time.fixedDeltaTime * speed;

        newPosition.x = Mathf.Clamp(newPosition.x, -Clampx, Clampx);
        newPosition.z = Mathf.Clamp(newPosition.z, -Clampz, Clampz);

        rb.MovePosition(newPosition);
    }

    void PlayStepSound()
    {
        audioSource.pitch = Random.Range(2.5f, 2.8f);
        audioSource.volume = Random.Range(0.7f, 0.9f);
        audioSource.PlayOneShot(stepAudio);
    }
    private void SetStepSound()
    {
        float currentChunkSpeed = levelGenerator.chunkSpeed;
        float currentSpeed = levelGenerator.currentMult;

        if (currentSpeed > 0)
        {
            timer += Time.deltaTime * (currentChunkSpeed * 0.3f + currentSpeed);

            if (timer >= baseStepInterval)
            {
                PlayStepSound();
                timer = 0;
            }
        }
    }

}
 