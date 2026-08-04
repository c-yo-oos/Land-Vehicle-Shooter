using UnityEngine;

public class HealPowerup : MonoBehaviour
{
    [SerializeField] float healAmount = 50;

    private int spawn;
    private HealPowerupSpawner spawner;

    public void SetSpawn(int index, HealPowerupSpawner spawnerRef)
    {
        spawn = index;
        spawner = spawnerRef;
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            Health health = col.GetComponentInParent<Health>();

            if (health != null)
            {
                health.Heal(healAmount);
            }
            spawner.FreeSpawnPoint(spawn);
            Destroy(gameObject);
        }
    }
}
