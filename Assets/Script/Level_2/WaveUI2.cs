using UnityEngine;
using TMPro;

public class WaveUI2 : MonoBehaviour
{
    [SerializeField] EnemySpawner2 spawner;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI enemyText;

    void Update()
    {
        if (spawner == null) return;

        int currentWave = spawner.GetCurrentWave();
        int maxWave = spawner.GetMaxWaves();
        int remaining = spawner.GetRemainingEnemies();
        int total = spawner.GetTotalEnemiesThisWave();

        waveText.text = "Wave " + currentWave + " / " + maxWave;
        enemyText.text = "Enemies " + remaining + " / " + total;
    }
}
