using UnityEngine;

public class SlimeDamageDealer : MonoBehaviour
{
    [Tooltip("Damage dealt to the player on contact.")]
    public float damageAmount = 10f;

    [Tooltip("Cooldown time (seconds) before slime can damage the player again.")]
    public float damageCooldown = 0.5f;

    private float lastDamageTime = -999f;

    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (Time.time >= lastDamageTime + damageCooldown)
            {
                PlayerHealth ph = collision.transform.GetComponent<PlayerHealth>();
                if (ph != null)
                {
                    ph.TakeDamage(damageAmount);
                    lastDamageTime = Time.time;
                    // Debug.Log("Player damaged by slime.");
                }
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            if (Time.time >= lastDamageTime + damageCooldown)
            {
                PlayerHealth ph = collision.transform.GetComponent<PlayerHealth>();
                if (ph != null)
                {
                    ph.TakeDamage(damageAmount);
                    lastDamageTime = Time.time;
                    // Debug.Log("Player damaged by slime.");
                }
            }
        }
    }
}
