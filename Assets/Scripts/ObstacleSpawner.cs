using System.Collections;
using UnityEngine;


public class ObstacleSpawner : MonoBehaviour
{

    [SerializeField] GameObject[] Obstacles;
    [SerializeField] Transform ObstacleParent;
    [SerializeField] float spawnWidth = 5f;

    void Start()
    {
        StartCoroutine(SpawnObstacleRoutine());
    }

    void SpawnObstacle()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);
        GameObject Obstacle = Obstacles[Random.Range(0, Obstacles.Length)];
        Instantiate(Obstacle, spawnPosition, Random.rotation, ObstacleParent);
    }

    IEnumerator SpawnObstacleRoutine()
    {
        while (true)
        {
            SpawnObstacle();
            yield return new WaitForSeconds(3f);
        }
    }

}
