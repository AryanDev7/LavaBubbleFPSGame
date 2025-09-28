using UnityEngine;

public class HoverBob : MonoBehaviour
{
    public float hoverHeight = 2f;       // how high above ground
    public float bobAmplitude = 0.5f;    // how much up/down
    public float bobSpeed = 2f;          // how fast

    private float baseY;

    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.position = new Vector3(
            transform.position.x,
            baseY + hoverHeight + bob,
            transform.position.z
        );
    }
}
