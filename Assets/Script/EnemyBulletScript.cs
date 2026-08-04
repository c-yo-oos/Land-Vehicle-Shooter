using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{
    [SerializeField] float damage = 20f;
    [SerializeField] float lifeTime = 5f;
    [SerializeField] GameObject hitVfx;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            Health health = col.gameObject.GetComponentInParent<Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            if (hitVfx != null)
            {
                ContactPoint contact = col.contacts[0];
                Quaternion rot = Quaternion.LookRotation(contact.normal);
                Instantiate(hitVfx, contact.point, rot);
            }

            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
