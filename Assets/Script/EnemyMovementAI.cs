using UnityEngine;
using UnityEngine.AI;

public class EnemyMovementAI : MonoBehaviour
{
    [SerializeField] GameObject[] leftWheels;
    [SerializeField] GameObject[] rightWheels;
    [SerializeField] float rotSpeed = 5;
    [SerializeField] float wheelRotSpeed = 200;

    NavMeshAgent enemy;
    Transform player;

    void Awake()
    {
        enemy = GetComponent<NavMeshAgent>();
        enemy.updateRotation = false;
    }

    // Update is called once per frame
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

        if (!enemy.isOnNavMesh)
        {
            return;
        }

        enemy.SetDestination(player.position);
        RotateBody();
        RotateWheels();
    }

    void RotateBody()
    {
        Vector3 direction = enemy.desiredVelocity;

        if (direction.magnitude > .1f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotSpeed * Time.deltaTime);
        }
    }

    void RotateWheels()
    {
        float speed = enemy.velocity.magnitude;

        if (speed < .1f)
        {
            return;
        }

        float wheelRot = speed * wheelRotSpeed * Time.deltaTime;

        foreach (GameObject wheel in leftWheels)
        {
            if (wheel) wheel.transform.Rotate(wheelRot, 0, 0);
        }

        foreach (GameObject wheel in rightWheels)
        {
            if (wheel) wheel.transform.Rotate(wheelRot, 0, 0);
        }
    }
}
