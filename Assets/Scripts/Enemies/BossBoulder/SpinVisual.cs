using UnityEngine;

/// <summary>
/// Visual-only script that spins the model based on rigidbody linear speed.
/// Attach to the model child. Set radius to approximate boulder radius (meters).
/// </summary>
public class SpinVisual : MonoBehaviour
{
    public Rigidbody sourceRb;      // the physics body (boss root)
    public float radius = 1.0f;     // approximate radius of the boulder (meters)
    public float maxSpinDegreesPerSec = 720f; // cap
    public float minSpinDegreesPerSec = 20f;  // when nearly stopped
    public bool useCircumference = true;

    void Awake()
    {
        sourceRb = GetComponentInParent<Rigidbody>();
    }
    void Update()
    {

        if (sourceRb == null) return;

        // horizontal speed
        float speed = new Vector3(sourceRb.linearVelocity.x, 0, sourceRb.linearVelocity.z).magnitude;

        // compute spin speed in degrees/sec using circumference formula:
        // angularSpeedRad = linearSpeed / radius; degrees = rad * (180/pi)
        float angularDegPerSec = radius > 0f ? (speed / radius) * Mathf.Rad2Deg : speed * 10f;
        // clamp and smooth
        angularDegPerSec = Mathf.Clamp(angularDegPerSec, minSpinDegreesPerSec, maxSpinDegreesPerSec);

        // compute rotation axis: perpendicular to up and velocity (so it rolls in move direction)
        Vector3 horizVel = new Vector3(sourceRb.linearVelocity.x, 0f, sourceRb.linearVelocity.z);
        if (horizVel.sqrMagnitude > 0.0001f)
        {
            Vector3 axis = Vector3.Cross(Vector3.up, horizVel.normalized).normalized;
            float angleThisFrame = angularDegPerSec * Time.deltaTime;
            transform.Rotate(axis, angleThisFrame, Space.World);
        }
    }
}
