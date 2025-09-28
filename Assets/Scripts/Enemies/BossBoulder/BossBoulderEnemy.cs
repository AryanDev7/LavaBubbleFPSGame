using UnityEngine;

public class BossBoulderEnemy : EnemyBase
{
    [Header("Movement tuning")]
    public float moveSpeed = 0f;        // current speed for reference (horizontal speed)
    public float acceleration = 8f;     // units/s²
    public float deceleration = 6f;     // units/s²
    public float maxSpeed = 12f;        // max movement speed
    public float maxRollDuration = 2f;  // kept for compatibility

    // --- new (small) tunables for rigidbody-based movement ---
    [Header("Target & cooldown")]
    public float rollTargetDistance = 30f;   // distance along ground to pick the target toward the player
    public float cooldownDuration = 0.5f;    // pause after arriving/hitting before retarget
    public float spawnTimer = 0f;
    public float minTimeBetweenSpawn = 10f;

    [Header("Collision (physics checks)")]
    public float collisionRadius = 0.6f;     // sphere radius used for spherecasts (approx boulder radius)
    public float skinWidth = 0.05f;          // inset so we don't stick to geometry
    public LayerMask collisionMask = ~0;     // which layers count as blocking (environment/player)
    public float raycastOriginHeight = 0.5f; // raise cast origin slightly above ground to avoid hitting floor colliders

    [Header("Blocked-target fallback")]
    public float maxBlockedAngleDeg = 30f;
    public int randomDirAttempts = 12;

    [Header("Visual")]
    public float visualRadius = 1f;          // used for visual rotation calculation (if still needed)

    [HideInInspector] public BossBoulderStateMachine stateMachine;

    // NEW: Rigidbody reference for physics movement
    [HideInInspector] public Rigidbody rb;

    protected override void Awake()
    {
        base.Awake();
        stateMachine = GetComponent<BossBoulderStateMachine>();

        // cache rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("BossBoulderEnemy requires a Rigidbody on the same GameObject.");
        }
        else
        {
            // recommended physics settings:
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            // keep the body from spinning (visual rotation handled on a child)
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    private void Start()
    {
        stateMachine.Initialize(this);
    }

    // IMPORTANT: run the state machine in FixedUpdate when controlling rb.linearVelocity
    private void FixedUpdate()
    {
        stateMachine.Perform();
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= minTimeBetweenSpawn)
        {
            spawnTimer = 0f;
            GetComponent<BossBoulderSpawner>()?.SpawnMinions();

        }
    }
}
