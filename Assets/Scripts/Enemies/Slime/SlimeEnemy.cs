using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SlimeEnemy : EnemyBase
{
    [Header("Slime Settings")]
    public float jumpForce = 5f;
    public float jumpForwardForce = 3f;
    public float jumpCooldown = 1.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;  // assign in inspector
    public Transform GroundCheck => groundCheck;     // public getter
    [HideInInspector] public SlimeStateMachine stateMachine;
    protected override void Awake()
    {
        base.Awake();
        stateMachine = GetComponent<SlimeStateMachine>();
    }

    private void Start()
    {
        if (stateMachine == null) Debug.LogError("SlimeStateMachine missing");
        else stateMachine.Initialize(this);
    }

    private void Update()
    {
        if (stateMachine != null)
            stateMachine.Perform();
    }

    private void OnDrawGizmosSelected()
    {
        if (PlayerTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, PlayerTransform.position);
        }
    }
}
