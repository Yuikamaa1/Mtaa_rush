using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraResponsiveFOV : MonoBehaviour
{
    [Header("Reference Setup (e.g. 9:16 portrait)")]
    public float referenceAspect = 9f / 16f;
    public float referenceVerticalFOV = 60f;

    [Header("Safety Clamps")]
    public float minFOV = 50f;
    public float maxFOV = 85f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateFOV();
    }

    private void UpdateFOV()
    {
        float currentAspect = (float)Screen.width / Screen.height;

        // Calculate target horizontal FOV from your reference 9:16 setup
        float refRad = referenceVerticalFOV * Mathf.Deg2Rad;
        float horizontalFOV = 2f * Mathf.Atan(Mathf.Tan(refRad * 0.5f) * referenceAspect);

        // Convert that horizontal FOV back to vertical FOV for this phone's screen
        float targetVerticalFOV = 2f * Mathf.Atan(Mathf.Tan(horizontalFOV * 0.5f) / currentAspect) * Mathf.Rad2Deg;

        cam.fieldOfView = Mathf.Clamp(targetVerticalFOV, minFOV, maxFOV);
    }
}