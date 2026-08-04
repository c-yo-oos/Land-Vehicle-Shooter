using UnityEngine;
using UnityEngine.InputSystem;

public class TankController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotSpeed = 120f;
    [SerializeField] float wheelRotSpeed = 200f;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform bulletSpawn;
    [SerializeField] float launchSpeed = 75;
    [SerializeField] float fireCooldown = 1.5f;
    [SerializeField] PlayerSfx playerSfx;

    [SerializeField] GameObject[] leftWheels;
    [SerializeField] GameObject[] righWheels;

    Rigidbody rb;
    PlayerInput playerInput;

    float lastFireTime;

    Vector2 moveInput;
    Vector2 lookInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        playerSfx = GetComponent<PlayerSfx>();
    }

    void OnEnable()
    {
        var actions = playerInput.actions;

        actions["Move Mobile"].performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        actions["Move Mobile"].canceled += ctx => moveInput = Vector2.zero;

        actions["Look Mobile"].performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        actions["Look Mobile"].canceled += ctx => lookInput = Vector2.zero;

        actions["Fire Mobile"].performed += ctx => Fire();
    }

    void FixedUpdate()
    {
        MoveTank(moveInput.y);
        RotateTank(moveInput.x);
        RotateWheels(moveInput.y, moveInput.x);
    }

    void Update()
    {
        RotateTurret(lookInput.x);
    }

    void MoveTank(float input)
    {
        Vector3 moveDir = transform.forward * input * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDir);
    }

    void RotateTank(float input)
    {
        float rot = input * rotSpeed * Time.fixedDeltaTime;
        Quaternion turnRot = Quaternion.Euler(0f, rot, 0f);
        rb.MoveRotation(rb.rotation * turnRot);
    }

    void RotateTurret(float input)
    {
        if (Mathf.Abs(input) > 0.01f)
        {
            transform.GetChild(0).Rotate(Vector3.up, input * 100f * Time.deltaTime);
        }
    }

    void RotateWheels(float moveInput, float rotInput)
    {
        float wheelRotation = moveInput * wheelRotSpeed * Time.deltaTime;

        foreach (GameObject wheel in leftWheels)
        {
            if (wheel != null)
            {
                wheel.transform.Rotate(wheelRotation - rotInput * wheelRotSpeed * Time.deltaTime, 0f, 0f);
            }
        }

        foreach (GameObject wheel in righWheels)
        {
            if (wheel != null)
            {
                wheel.transform.Rotate(wheelRotation + rotInput * wheelRotSpeed * Time.deltaTime, 0f, 0f);
            }
        }
    }

    void Fire()
    {
        if (Time.time < lastFireTime + fireCooldown)
        {
            return;
        }

        lastFireTime = Time.time;

        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position + bulletSpawn.forward * 1.5f, bulletSpawn.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = bulletSpawn.forward * launchSpeed;

        Collider bulletCol = bullet.GetComponent<Collider>();
        Collider[] tankColliders = GetComponentsInChildren<Collider>();

        foreach (Collider col in tankColliders)
        {
            Physics.IgnoreCollision(bulletCol, col);
        }

        if (playerSfx != null)
        {
            playerSfx.PlayFireSound();
        }
    }
}
