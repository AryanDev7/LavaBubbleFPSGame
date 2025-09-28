using UnityEngine;

public class BossBoulderDamageDealer : MonoBehaviour
{
    [Tooltip("Damage dealt to the player on contact.")]
    public float damageAmount = 30f;

    [Tooltip("Cooldown time (seconds) before Boulder can damage player again.")]
    public float damageCooldown = 0.5f;
    private float damageTimer = 0f;

    private void Update()
    {
        damageTimer += Time.deltaTime;
    }

    private void TryDamage(Transform hitTransform)
    {
        if (hitTransform.CompareTag("Player") && damageTimer > damageCooldown)
        {
            PlayerHealth health = hitTransform.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
                damageTimer = 0f;
                // Debug.Log("Damage Applied");
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        TryDamage(collision.transform);
    }

    private void OnTriggerStay(Collider collision)
    {
        TryDamage(collision.transform);
    }
}
