using System.Collections.Generic;
using UnityEngine;

public class ChunkScript : MonoBehaviour
{
    [SerializeField] GameObject barrierPrefab;
    [SerializeField] GameObject coin;
    [SerializeField] GameObject soul;
    [SerializeField] float[] lanes = { -2.5f, 0f, 2.5f };
    float coinSpawnChance = 0.3f;
    float soulSpawnChance = 0.1f;

    List<int> availableLanes = new List<int> { 0, 1, 2 };
    private void Start()
    {
        SpawnBarrier();
        SpawnItem();
    }

    void SpawnBarrier()
    {
        if(availableLanes.Count == 0) return;
        int barrierCount = Random.Range(1, lanes.Length );

        for (int i=0; i < barrierCount; i++)
        {
            int selectedLane = SelectLane(availableLanes);

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], (transform.position.y - 0.4f), transform.position.z);
            Instantiate(barrierPrefab, spawnPosition, Quaternion.identity, transform);
        }
    }

    void SpawnItem()
    {
        // 1. Yol kalmadıysa direkt çık
        if (availableLanes.Count == 0) return;

        // 2. Bir şans değeri belirle (0 ile 1 arası)
        float chance = Random.value;

        // 3. Mevcut şeritlerden birini seç (İkisinden biri için ortak)
        int selectedLane = SelectLane(availableLanes);
        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y + 0.7f, transform.position.z);

        // 4. MANTIK: Önce Soul şansına bak, olmazsa Coin şansına bak
        if (chance < soulSpawnChance)
        {
            Instantiate(soul, spawnPosition, Quaternion.identity, transform);
        }
        else if (chance < (soulSpawnChance + coinSpawnChance))
        {
            // Not: Burada olasılıkları topluyoruz ki ikisi birbirini dışlasın (Exclusive)
            Instantiate(coin, spawnPosition, Quaternion.identity, transform);
        }
    }

    private static int SelectLane(List<int> availableLanes)
    {
        int laneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[laneIndex];
        availableLanes.RemoveAt(laneIndex);
        return selectedLane;
    }
}
