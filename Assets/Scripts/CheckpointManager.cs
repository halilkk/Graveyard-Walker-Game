using TMPro;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] TextMeshPro checkpoint;

    LevelGenerator levelGenerator;
    GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        if (checkpoint == null)
        {
            Debug.LogError($"{gameObject.name} objesinde Checkpoint referansı EKSİK!", gameObject);
            return;
        }
        levelGenerator = FindFirstObjectByType<LevelGenerator>(); 
        SpawnCheckpoint();
    }

    private void SpawnCheckpoint()
    {
        Vector3 cpPos = new Vector3(transform.position.x + 0.3f, transform.position.y + 2f, transform.position.z - 4f);
        int checkpointn = LevelGenerator.checkpointNum;
        TextMeshPro checkPoint = Instantiate(checkpoint, cpPos, Quaternion.identity, transform);
        checkPoint.text = "Gate " + checkpointn;
        if (checkpointn == 100)
        {
            gameManager.OneinMillion();
        }
    }

}
