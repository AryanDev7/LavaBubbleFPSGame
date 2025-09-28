using UnityEngine;

public class SlimeAttackState : BaseState
{
    private float jumpTimer;
    [Header("Jump Settings")]
    public float jumpCooldown = 1.5f;     // Time between jumps
    public float jumpForce = 5f;          // Upwards force
    public float forwardForce = 3f;       // Forward force towards player

    private Rigidbody rb;

    public override void Enter()
    {
        jumpTimer = jumpCooldown; // ready to jump immediately
        rb = enemy.GetComponent<Rigidbody>();
        if (rb == null)
            Debug.LogError("Slime needs a Rigidbody component!");
    }

    public override void Perform()
    {

        if (enemy.PlayerTransform == null) return;

        // Rotate to face the player
        Vector3 direction = (enemy.PlayerTransform.position - enemy.transform.position);
        direction.y = 0; // keep horizontal
        if (direction != Vector3.zero)
            enemy.transform.rotation = Quaternion.LookRotation(direction);

        jumpTimer += Time.deltaTime;
        if (jumpTimer >= jumpCooldown)
        {
            // Apply hop
            Vector3 jumpVelocity = (enemy.transform.forward * forwardForce) + Vector3.up * jumpForce;
            rb.linearVelocity = jumpVelocity;

            jumpTimer = 0f;
        }
    }

    public override void Exit()
    {
        // optional: stop movement
        if (rb != null)
            rb.linearVelocity = Vector3.zero;
    }
}
