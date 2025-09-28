using UnityEngine;

public class Orbit : MonoBehaviour
{
    public Transform centerObject;   // assign the rock
    public float orbitSpeed = 50f;   // degrees per second
    public float orbitRadius = 1.5f;
    public Vector3 orbitAxis = Vector3.up;
    public float angleOffset = 0f;   // start position in degrees

    private float angle;

    void Start()
    {
        angle = angleOffset; // give each shard a different start angle
    }

    void Update()
    {
        if (centerObject == null) return;

        angle += orbitSpeed * Time.deltaTime;
        float radians = angle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(radians), 0, Mathf.Sin(radians)) * orbitRadius;
        transform.position = centerObject.position + offset;
        transform.RotateAround(centerObject.position, orbitAxis, orbitSpeed * Time.deltaTime);
    }
}
