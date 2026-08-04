using UnityEngine;

public class EnemyTurretAI : MonoBehaviour
{
    [SerializeField] float turretRotSpeed = 2;

    Transform player;

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                return;
            }
        }

        RotateTurret();
    }

    void RotateTurret()
    {
        Vector3 direction = player.position - transform.position;

        direction.y = 0f; // keep turret horizontal

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turretRotSpeed * 100f * Time.deltaTime
        );
    }
}
