using UnityEngine;

public class collectableRotate : MonoBehaviour
{
    [SerializeField] float firstSpeed = 3f;
    [SerializeField] float secondSpeed = 2f;

    // Shared across all coins so they alternate automatically
    private static int coinCounter = 0;

    private float rotateSpeed;

    void Awake()
    {
        rotateSpeed = (coinCounter % 2 == 0) ? firstSpeed : secondSpeed;
        coinCounter++;
    }

    void Update()
    {
        transform.Rotate(0f, rotateSpeed, 0f, Space.World);
    }
}