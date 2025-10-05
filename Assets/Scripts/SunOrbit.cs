using UnityEngine;

public class SunOrbit : MonoBehaviour
{
    [Header("Orbit Speed")]
    [Tooltip("The speed at which the light rotates on each axis. A positive X value creates a sunrise/sunset effect.")]
    public Vector3 rotationSpeed = new Vector3(10f, 0f, 0f);

    void Update()
    {
        // Continuously rotate the object this script is attached to.
        // Time.deltaTime makes the rotation smooth and independent of the frame rate.
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
