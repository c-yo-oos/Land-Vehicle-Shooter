using UnityEngine;

public class PlayerBulletScript : MonoBehaviour
{
    [SerializeField] float lifeTime = 5;
    [SerializeField] float damage = 40;
    [SerializeField] GameObject hitVfx;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Enemy"))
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
