using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner3 : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform[] spawnPoints;

    [SerializeField] float timeBetweenWaves = 3;

    int currentWave = 0;
    int maxWaves = 3;
    int enemiesThisWave;
    bool waveInProgress;

    List<GameObject> aliveEnemies = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartWave();
    }

    // Update is called once per frame
    void Update()
    {
        aliveEnemies.RemoveAll(enemy => enemy == null);

        if (waveInProgress && aliveEnemies.Count == 0)
        {
            waveInProgress = false;

            if (currentWave < maxWaves)
            {
                Invoke(nameof(StartWave), timeBetweenWaves);
            }
            else
            {
                GameManager.Instance.WinGame();
            }
        }
    }

    void StartWave()
    {
        currentWave++;

        if (currentWave == 1)
        {
            enemiesThisWave = 4;
        }
        else if (currentWave == 2)
        {
            enemiesThisWave = 5;
        }
        else if (currentWave == 3)
        {
            enemiesThisWave = 6;
        }

        for (int i = 0; i < enemiesThisWave; i++)
        {
            SpawnEnemy();
        }

        waveInProgress = true;
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        GameObject enemy = Instantiate(enemyPrefab, spawnPoints[randomIndex].position, spawnPoints[randomIndex].rotation);

        aliveEnemies.Add(enemy);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemy();
        }
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }

    public int GetMaxWaves()
    {
        return maxWaves;
    }

    public int GetRemainingEnemies()
    {
        return aliveEnemies.Count;
    }

    public int GetTotalEnemiesThisWave()
    {
        return enemiesThisWave;
    }
}
