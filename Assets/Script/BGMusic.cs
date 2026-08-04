using UnityEngine;

public class BGMusic : MonoBehaviour
{
    AudioSource audioSource;

    void Awake()
    {
        if (FindObjectsOfType<BGMusic>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
