using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using System.Collections;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] chunkK;
    [SerializeField] private GameObject chunkCheckpoint;
    [SerializeField] private Transform chunkParent;
    [SerializeField] private Animator animator;
    [SerializeField] private float chunkSize = 10f;
    [SerializeField] public float chunkSpeed = 7f;
    [SerializeField] private float minSpeed;
    private float maxSpeed = 20f;
    [SerializeField] private float chunkLength = 10f;

    public float currentMult;


    PlayerMovement playerMovement;


    //GameObject[] chunks = new GameObject[10];
    List<GameObject> chunks = new List<GameObject>();

    float chunksSpawned;
    public static int checkpointNum = 0;

    private void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        spawnChunk();
        checkpointNum = 0;
    }
    void Update()
    {
        moveChunk();
        SetAnimatorSpeedMovement();

        if (chunkSpeed > maxSpeed)
        {
            chunkSpeed = maxSpeed;
        }
    }

    private void spawnChunk()
    {
        for (int i = 0; i < chunkSize; i++)
        {
            spawnSingularChunk();
        }
    }

    private void spawnSingularChunk()
    {
        float spawnZPos = calculateSpawnZPos();
        int chunkIndex = Random.Range(0, chunkK.Length);
        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnZPos);   

        GameObject chunkToSpawn = ChooseChunk();
        GameObject newchunk = Instantiate(chunkToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunks.Add(newchunk);
        
        chunksSpawned++;
    }

    GameObject ChooseChunk()
    { 
        GameObject chunkToSpawn;

        if(chunksSpawned % 10 == 0 && chunksSpawned > 0)
        {
            chunkToSpawn = chunkCheckpoint;
            checkpointNum++;
        }
        else
        {
            chunkToSpawn = chunkK[Random.Range(0, chunkK.Length)];
        }
        return chunkToSpawn;
    }

    float calculateSpawnZPos()
    {
        float spawnZPos;

        if (chunks.Count == 0)
        {
            spawnZPos = transform.position.z;
        }
        else
        {
            spawnZPos = chunks[chunks.Count - 1].transform.position.z + chunkLength;    
        }
        return spawnZPos;
    }

    void moveChunk()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(Vector3.back * chunkSpeed * Time.deltaTime);

            if (chunk.transform.position.z < Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk);
                Destroy(chunk);
                spawnSingularChunk();
            }
        }
    }

    public IEnumerator ObstacleHit(float cdtime)
    {
        float originalSpeed = chunkSpeed;
        chunkSpeed = 0.5f;
        playerMovement.enabled = false;

        yield return new WaitForSeconds(cdtime);
        playerMovement.enabled = true;

        float elapsed = 0f;
        float accelerateTime = 1f;

        while (elapsed < accelerateTime)
        {
            elapsed += Time.deltaTime;

            chunkSpeed = Mathf.Lerp(0.5f, originalSpeed, elapsed / accelerateTime);
            yield return null;
        }
        chunkSpeed = originalSpeed;
        CalculateGravity();
        SetAnimatorSpeed();
    }
    public void ChangeSpeed(float speedAmount)
    {
        if(chunkSpeed < minSpeed) chunkSpeed = minSpeed;
        chunkSpeed -= speedAmount;
        CalculateGravity();
        SetAnimatorSpeed();
    }

    void CalculateGravity()
    {
        Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, -chunkSpeed * (2f));
    }

    float SetAnimatorSpeed()
    { 
        animator.SetFloat("runMult", chunkSpeed*8/50);
        return animator.GetFloat("runMult");
    }

    void SetAnimatorSpeedMovement()
    {
        currentMult = SetAnimatorSpeed();

        if(playerMovement.movement.y > 0)
        {
            animator.SetBool("iswalking", false);
            animator.SetFloat("runMult", currentMult + 0.5f);
        }
        else if(playerMovement.movement.y < 0)
        {
            animator.SetBool("iswalking", true);
        }
        else
        {
            animator.SetBool("iswalking", false);
            animator.SetFloat("runMult", currentMult);
        }
    }

    public IEnumerator EndGame(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        chunkSpeed = 0f;
    }
}

