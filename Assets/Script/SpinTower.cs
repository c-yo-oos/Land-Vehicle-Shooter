using UnityEngine;

public class SpinTower : MonoBehaviour
{
    [SerializeField] float spinSpeed = 90;

    int rightFingerId = -1;
    float halfScreenWidth;
    Vector2 lookInput;

    void Start()
    {
        halfScreenWidth = Screen.width / 2;
    }

    // Update is called once per frame
    void Update()
    {
        GetTouchInput();
        RotateTower();
    }

    void GetTouchInput()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            switch (t.phase)
            {
                case TouchPhase.Began:
                    if (t.position.x > halfScreenWidth && rightFingerId == -1)
                        rightFingerId = t.fingerId;
                    break;

                case TouchPhase.Moved:
                    if (t.fingerId == rightFingerId)
                        lookInput = t.deltaPosition;
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (t.fingerId == rightFingerId)
                    {
                        rightFingerId = -1;
                        lookInput = Vector2.zero;
                    }
                    break;
            }
        }
    }

    void RotateTower()
    {
        if (rightFingerId != -1)
        {
            transform.Rotate(Vector3.up, lookInput.x * spinSpeed * Time.deltaTime);
        }
    }
}
