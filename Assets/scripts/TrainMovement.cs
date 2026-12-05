using UnityEngine;

public class TrainMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Speed at which the train moves toward the player")]
    public float moveSpeed = 7.0f;

    [Tooltip("The total distance the train travels before destroying itself for memory cleanup")]
    public float travelDistance = 45.0f;

    private Vector3 startPosition;
    private TrainColorRandomizer colorRandomizer;

    void Start()
    {
        // Store the initial spawn position and cache the color randomizer component
        startPosition = transform.position;
        colorRandomizer = GetComponent<TrainColorRandomizer>();

        // Optional: give it a random shade right when it spawns
        if (colorRandomizer != null)
        {
            colorRandomizer.ApplyRandomShade();
        }
    }

    void Update()
    {
        // Move the train backward along the Z-axis (toward the player)
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

        // Calculate how far the train has traveled from its starting point
        float distanceTraveled = Vector3.Distance(startPosition, transform.position);

        // If it exceeds the set distance, destroy it to free up memory
        if (distanceTraveled >= travelDistance)
        {
            Destroy(gameObject);
        }
    }
}