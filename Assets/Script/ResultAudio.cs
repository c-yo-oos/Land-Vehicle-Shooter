using UnityEngine;

public class ResultAudio : MonoBehaviour
{
    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        BGMusic bg = FindObjectOfType<BGMusic>();
        if (bg != null)
        {
            bg.StopMusic();
        }

        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
