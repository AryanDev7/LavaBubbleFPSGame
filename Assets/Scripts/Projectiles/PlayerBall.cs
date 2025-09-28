using UnityEngine;

public class PlayerBall : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 5f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        return; // do nothing if it's the player
        
        var hit = collision.gameObject;
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (hit.layer == enemyLayer)
        {
            var health = hit.GetComponentInParent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(20f, collision.contacts[0].point);
            }
        }

        Destroy(gameObject);
    }

}
