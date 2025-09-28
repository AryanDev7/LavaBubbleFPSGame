using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FloatingRockEnemy : EnemyBase
{
    [Header("Floating Rock Settings")]
    public float stopDistanceFromPlayer = 20f;
    public float minDistanceFromPlayer = 8.5f;   // retreat distance
    public float roamRadius = 10f;              // darting distance
    public float dartInterval = 3f;

    [Header("Weapon Values")]
    public Transform shardBarrel;
    public GameObject shardPrefab;
    [Range(0.1f, 10f)]
    public float fireRate;

    [HideInInspector] public FloatingRockStateMachine stateMachine;

    [HideInInspector] public NavMeshAgent Agent { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = GetComponent<FloatingRockStateMachine>();

        // Cache NavMeshAgent
        Agent = GetComponent<NavMeshAgent>();

        if (shardBarrel == null)
        {
            shardBarrel = transform.Find("ShardBarrel"); // exact child name
            if (shardBarrel == null)
                Debug.LogError("Shard barrel not found on " + name);
        }
    }

    private void Start()
    {
        if (stateMachine == null) Debug.LogError("FloatingRockStateMachine missing");
        else stateMachine.Initialize(this);
    }

    private void Update()
    {
        stateMachine?.Perform();
    }
}
