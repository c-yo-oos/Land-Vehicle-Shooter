using UnityEngine;

public class EnemyShootingAI : MonoBehaviour
{
    [SerializeField] Transform bulletSpawn;
    [SerializeField] GameObject bulletPrefab;

    [SerializeField] float fireCooldown = 2f;
    [SerializeField] float launchSpeed = 60f;
    [SerializeField] float shootingAngleTolerance = 10f;

    float lastFireTime;
    Transform player;

    void Update()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
            else
            {
                return;
            }
        }

        if (Time.time < lastFireTime + fireCooldown)
        {
            return;
        }

        Vector3 dirToPlayer = (player.position - bulletSpawn.position).normalized;
        float angle = Vector3.Angle(bulletSpawn.forward, dirToPlayer);

        if (angle < shootingAngleTolerance)
        {
            Fire();
            lastFireTime = Time.time;
        }
    }

    void Fire()
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            bulletSpawn.position + bulletSpawn.forward * 1.5f,
            bulletSpawn.rotation
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = bulletSpawn.forward * launchSpeed;

        Collider bulletCol = bullet.GetComponent<Collider>();
        Collider[] myCols = GetComponentsInChildren<Collider>();

        foreach (Collider col in myCols)
        {
            Physics.IgnoreCollision(bulletCol, col);
        }
    }
}
