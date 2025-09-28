using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    [HideInInspector] public float currentHealth;
    private bool isDead = false;

    [Header("Damage Visuals")]
    public float flashDuration = 0.2f;
    public Color flashColor = Color.red;
    private Renderer[] renderers;
    private Color[][] originalColors;

    [Header("Death")]
    public int scoreValue = 10;
    public float deathScaleTime = 0.6f;
    public GameObject deathEffectPrefab;
    public float destroyDelay = 0.1f;

    [Header("Events")]
    public UnityEvent OnDamaged;
    public UnityEvent OnDied;

    void Awake()
    {
        currentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();

        originalColors = new Color[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
        {
            var mats = renderers[i].materials;
            originalColors[i] = new Color[mats.Length];
            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_Color"))
                    originalColors[i][j] = mats[j].color;
                else
                    originalColors[i][j] = Color.white;
            }
        }
    }

    public bool TakeDamage(float amount, Vector3 hitPoint = default)
    {
        if (isDead) return false;

        currentHealth -= amount;
        OnDamaged?.Invoke();

        if (flashDuration > 0f)
            StartCoroutine(FlashCoroutine());

        if (currentHealth <= 0f)
        {
            Die();
        }

        return true;
    }

    private IEnumerator FlashCoroutine()
    {
        float end = Time.time + flashDuration;

        for (int i = 0; i < renderers.Length; i++)
        {
            var mats = renderers[i].materials;
            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_Color"))
                    mats[j].color = flashColor;
            }
        }

        while (Time.time < end)
            yield return null;

        for (int i = 0; i < renderers.Length; i++)
        {
            var mats = renderers[i].materials;
            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_Color"))
                    mats[j].color = originalColors[i][j];
            }
        }
    }

    private void Die()
    {

        if (isDead) return;
        isDead = true;
        OnDied?.Invoke();

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(scoreValue);
            
        // disable common components so enemy stops acting
        DisableEnemyBehaviour();

        // spawn effect (optional)
        if (deathEffectPrefab != null)
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);

        // do a simple scale down and destroy
        StartCoroutine(DeathScaleAndDestroy());
    }

    private void DisableEnemyBehaviour()
    {
        // Disable NavMeshAgent if present
        var navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navAgent != null) navAgent.enabled = false;

        // Disable obvious AI/state machine scripts
        foreach (var mb in GetComponents<MonoBehaviour>())
        {
            if (mb == this) continue;
            var tname = mb.GetType().Name;
            if (tname.Contains("StateMachine") || tname.Contains("State") ||
                tname.Contains("Enemy") || tname.Contains("AI") || tname.Contains("Motor"))
                mb.enabled = false;
        }

        // disable colliders
        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = false;
    }

    private IEnumerator DeathScaleAndDestroy()
    {
        float t = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = Vector3.zero;
        while (t < deathScaleTime)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t / deathScaleTime);
            yield return null;
        }

        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!Application.isPlaying) currentHealth = maxHealth;
    }
#endif
}
