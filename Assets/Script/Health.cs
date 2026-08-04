using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100;
    [SerializeField] bool isPlayer = false;
    [SerializeField] GameObject deathVfx;

    float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isPlayer)
        {
            GameManager.Instance.PlayerDied();
            gameObject.SetActive(false);
        }
        else
        {
            if (deathVfx != null)
            {
                Instantiate(deathVfx, transform.position, Quaternion.identity);
            }

            GameManager.Instance.UnregisterEnemy();
            Destroy(gameObject);
        }
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}
