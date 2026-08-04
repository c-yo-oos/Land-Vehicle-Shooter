using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] Health playerHealth;
    [SerializeField] Image healthFill;

    // Update is called once per frame
    void Update()
    {
        if (playerHealth != null)
        {
            healthFill.fillAmount = playerHealth.GetHealthPercent();
        }
    }
}
