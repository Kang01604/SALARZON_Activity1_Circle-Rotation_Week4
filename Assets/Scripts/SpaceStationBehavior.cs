using UnityEngine;

public class SpaceStationBehavior : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("The maximum speed the station can rotate on the Y and Z axes.")]
    public float maxYZRotationSpeed = 10f;
    [Tooltip("How fast the station wobbles on its X-axis.")]
    public float xWobbleSpeed = 0.8f;

    [Header("Movement Settings")]
    [Tooltip("How fast the station bobs up and down.")]
    public float bobSpeed = 0.5f;
    [Tooltip("How high and low the station will bob.")]
    public float bobHeight = 1f;

    // Private variables for rotation
    private Vector3 randomRotationSpeeds;
    private float currentYRotation;
    private float currentZRotation;

    // Private variable for movement
    private Vector3 startPosition;

    void Start()
    {
        // Store the initial position for the bobbing calculation.
        startPosition = transform.position;

        // Pick random rotation speeds for ONLY the Y and Z axes.
        randomRotationSpeeds = new Vector3(
            0, 
            Random.Range(-maxYZRotationSpeed, maxYZRotationSpeed),
            Random.Range(-maxYZRotationSpeed, maxYZRotationSpeed)
        );

        // Store the starting rotation to build upon it over time.
        currentYRotation = transform.localEulerAngles.y;
        currentZRotation = transform.localEulerAngles.z;
    }

    void Update()
    {
        // --- Rotation Logic ---

        float newX = -90f + (Mathf.Sin(Time.time * xWobbleSpeed) * 10f);

        currentYRotation += randomRotationSpeeds.y * Time.deltaTime;
        currentZRotation += randomRotationSpeeds.z * Time.deltaTime;

        transform.rotation = Quaternion.Euler(newX, currentYRotation, currentZRotation);


        // --- Movement Logic ---
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
}