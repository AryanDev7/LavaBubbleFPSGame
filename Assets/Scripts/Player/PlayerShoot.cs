using UnityEngine;
using System.Collections;

public class PlayerShoot : MonoBehaviour
{
    [Tooltip("Prefab for projectile")]
    public GameObject projectilePrefab;
    [Tooltip("Projectile Spawn point")]
    public Transform firePoint;
    [Tooltip("Projectile Speed")]
    public float projectileSpeed = 25f;
    public float fireRate = 1f;
    private float fireTimer = 0f;
    void Update()
    {
        fireTimer += Time.deltaTime;
    }

    public void Shoot()
    {
        if (fireTimer >= fireRate)
        {
            if (projectilePrefab == null || firePoint == null)
            {
                Debug.LogWarning("Player shoot or firepoint is not defined prefab!");
                return;
            }

            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                rb.useGravity = false;
                rb.linearVelocity = firePoint.forward * projectileSpeed;
            }

            fireTimer = 0f;           
            Debug.Log("Player Fired");
        }
    }
}
