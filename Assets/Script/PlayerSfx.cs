using UnityEngine;

public class PlayerSfx : MonoBehaviour
{
    [SerializeField] AudioSource engineAS;
    [SerializeField] AudioSource fireAS;

    [SerializeField] AudioClip idleClip;
    [SerializeField] AudioClip moveClip;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        engineAS.clip = idleClip;
        engineAS.loop = true;
        engineAS.Play();
    }

    // Update is called once per frame
    void Update()
    {
        HandleEngineSound();
    }

    void HandleEngineSound()
    {
        if (rb.linearVelocity.magnitude > .1f)
        {
            if (engineAS.clip != moveClip)
            {
                engineAS.clip = moveClip;
                engineAS.Play();
            }
        }
        else
        {
            if (engineAS.clip != idleClip)
            {
                engineAS.clip = idleClip;
                engineAS.Play();
            }
        }
    }

    public void PlayFireSound()
    {
        fireAS.Play();
    }
}
