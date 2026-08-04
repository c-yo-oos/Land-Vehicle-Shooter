using UnityEngine;
using System.Collections.Generic;

public class HealPowerupSpawner : MonoBehaviour
{
    [SerializeField] GameObject healPrefab;
    [SerializeField] Transform[] spawnPoints;

    [SerializeField] float spawnInterval = 5;
    [SerializeField] int maxPowerups = 3;

    private float timer;
    private List<int> occupiedSpawn = new List<int>();

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0;

            if (occupiedSpawn.Count < maxPowerups)
            {
                SpawnPowerup();
            }
        }
    }

    void SpawnPowerup()
    {
        List<int> availableSpawner = new List<int>();

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (!occupiedSpawn.Contains(i))
            {
                availableSpawner.Add(i);
            }
        }

        if (availableSpawner.Count == 0)
        {
            return;
        }

        int randomIndex = availableSpawner[Random.Range(0, availableSpawner.Count)];

        Transform spawnPoint = spawnPoints[randomIndex];

        GameObject powerup = Instantiate(healPrefab, spawnPoint.position, spawnPoint.rotation);

        occupiedSpawn.Add(randomIndex);
        powerup.GetComponent<HealPowerup>().SetSpawn(randomIndex, this);
    }

    public void FreeSpawnPoint(int index)
    {
        occupiedSpawn.Remove(index);
    }
}