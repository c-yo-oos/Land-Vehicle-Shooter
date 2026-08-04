using UnityEngine;

public class VfxDestroy : MonoBehaviour
{
    [SerializeField] float lifeTime = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}
