using UnityEngine;

public class MainMenuMusic : MonoBehaviour
{
    void Awake()
    {
        if (FindObjectsOfType<MainMenuMusic>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}
