using UnityEngine;
using UnityEngine.InputSystem;

public class Rotator3D : MonoBehaviour
{
    [Header("Orbit Settings")]
    public float rotationSpeed = 75f;
    public GameObject centerObject;

    [Header("Orbiter Settings")]
    public Transform orbiterTransform;
    public float turnSpeed = 8f; // Controls how fast the ship animates its turn

    private bool isRotatingClockwise = true;
    private Quaternion targetOrbiterRotation; // The rotation the ship will smoothly turn towards

    void Start()
    {
        // At the start, the target rotation is simply the ship's initial rotation
        if (orbiterTransform != null)
        {
            targetOrbiterRotation = orbiterTransform.localRotation;
        }
    }

    void Update()
    {
        // --- Input Logic ---
        bool spacebarPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool centerObjectClicked = false;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == centerObject)
            {
                centerObjectClicked = true;
            }
        }

        if (spacebarPressed || centerObjectClicked)
        {
            isRotatingClockwise = !isRotatingClockwise;

            // Calculate the new target by rotating the current target 180 degrees
            targetOrbiterRotation *= Quaternion.Euler(0, 180, 0);
        }

        // --- Pivot Rotation Logic ---
        float direction = isRotatingClockwise ? -1f : 1f;
        transform.Rotate(Vector3.up * rotationSpeed * direction * Time.deltaTime);

        // --- Smooth Animation Logic ---
        // Every frame, smoothly move the ship's current rotation towards the target rotation
        if (orbiterTransform != null)
        {
            orbiterTransform.localRotation = Quaternion.Slerp(orbiterTransform.localRotation, targetOrbiterRotation, Time.deltaTime * turnSpeed);
        }
    }
}