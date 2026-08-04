using UnityEngine;

public class EnemySfx : MonoBehaviour
{
    [SerializeField] AudioSource engineSource;
    [SerializeField] AudioSource fireSource;

    [SerializeField] AudioClip idleClip;
    [SerializeField] AudioClip moveClip;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        engineSource.clip = idleClip;
        engineSource.loop = true;
        engineSource.Play();
    }

    void Update()
    {
        HandleEngineSound();
    }

    void HandleEngineSound()
    {
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            if (engineSource.clip != moveClip)
            {
                engineSource.clip = moveClip;
                engineSource.Play();
            }
        }
        else
        {
            if (engineSource.clip != idleClip)
            {
                engineSource.clip = idleClip;
                engineSource.Play();
            }
        }
    }

    public void PlayFireSound()
    {
        fireSource.Play();
    }
}
