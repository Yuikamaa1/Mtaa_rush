using UnityEngine;

public class SpeedEscalation : MonoBehaviour
{
    [Header("References")]
    public playerMovement movement;

    [Header("Speed Progression")]
    public float speedIncreasePerSecond = 0.15f;
    public float maxPlayerSpeed = 19f;
    public bool scaleWithDistance = false;
    public float speedIncreasePer100Distance = 0.5f;

    private int lastDistanceCheckpoint = 0;

    void Awake()
    {
        if (movement == null)
            movement = GetComponent<playerMovement>();
    }

    void Update()
    {
        if (movement == null || !movement.enabled) return;
        if (movement.playerSpeed <= 0f) return;

        float nextSpeed = movement.playerSpeed;

        if (!scaleWithDistance)
        {
            nextSpeed += speedIncreasePerSecond * Time.deltaTime;
        }
        else
        {
            int currentCheckpoint = masterInfo.distanceRun / 100;
            if (currentCheckpoint > lastDistanceCheckpoint)
            {
                int steps = currentCheckpoint - lastDistanceCheckpoint;
                lastDistanceCheckpoint = currentCheckpoint;
                nextSpeed += steps * speedIncreasePer100Distance;
            }
        }

        nextSpeed = Mathf.Min(nextSpeed, maxPlayerSpeed);
        movement.playerSpeed = nextSpeed;
    }
}