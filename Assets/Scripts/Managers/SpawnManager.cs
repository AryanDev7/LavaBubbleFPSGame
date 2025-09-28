using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn points")]
    public List<Transform> spawnPoints = new List<Transform>();

    [System.Serializable]
    public class EnemyEntry
    {
        public string name;
        public GameObject prefab;
        [Tooltip("Threat contributed by this enemy when spawned.")]
        public int threatValue = 1;
        [Tooltip("Minimum time (in seconds) since game start before this enemy can spawn.")]
        public float minSpawnTime = 10f;
        [Tooltip("Weight for random selection among eligible entries (higher = more likely).")]
        public int weight = 1;
    }

    [Header("Enemy pool (per-prefab settings)")]
    public List<EnemyEntry> enemyPrefabs = new List<EnemyEntry>();

    [Header("Spawn timing / threat")]
    public float spawnProcessInterval = 15f;
    public int initialGameThreat = 2;
    public int threatIncreaseAmount = 1;
    public float threatIncreaseInterval = 5f;

    [Header("Spawn placement")]
    public float spawnRadius = 6f;
    public int maxPositionAttempts = 12;
    public float navMeshSampleDistance = 5f;
    public float spawnHeightOffset = 0f;

    [Header("Guaranteed spawns")]
    [Tooltip("If true, a boulder will spawn once at a random spawn point, then resets to false.")]
    public bool spawnBoulder = false;
    public bool guaranteeTimedBoulder = true;
    public float guaranteeBoulderInterval = 60f;

    [Header("Balancing / caps")]
    [Tooltip("Hard cap on game threat level (prevents runaway spawn budgets).")]
    public int maxGameThreatCap = 100;
    [Tooltip("When computing per-prefab proportional spawn limits, multiply the expected counts by this factor (>=1 allows some rounding room).")]
    public float proportionalSpawnFactor = 1.0f;
    [Tooltip("Maximum number of spawns attempted in a single process cycle (safety).")]
    public int maxSpawnsThisCycle = 50;

    [Header("Spawn batching (smooth out many spawns across a few seconds)")]
    [Tooltip("How long (seconds) to spread a single process cycle's spawns across (max).")]
    public float spawnBatchDuration = 3f;
    [Tooltip("Minimum delay between individual spawns in a batch")]
    public float minBatchInterval = 0.05f;

    [Header("Misc / debug")]
    public bool immediateFirstSpawn = true; // if true, do one spawn cycle right away on Start
    [SerializeField, ReadOnly] private int currentThreatLevel;
    [SerializeField, ReadOnly] private float elapsedTime;

    private int gameThreatLevel;
    private Coroutine spawnRoutine;
    private Coroutine threatRoutine;
    private Coroutine boulderRoutine;
    private float startTime;

    private void Awake()
    {
        gameThreatLevel = Mathf.Max(0, initialGameThreat);

        GameManager.OnGameStart += OnGameStart;
        GameManager.OnGameOver += OnGameOver;
    }

    private void OnDestroy()
    {
        GameManager.OnGameStart -= OnGameStart;
        GameManager.OnGameOver -= OnGameOver;
    }

    private void OnGameStart()
    {
        startTime = Time.time;
        StartSpawning();
    }

    private void OnGameOver() => StopSpawning();

    public void StartSpawning()
    {
        StopSpawning();
        threatRoutine = StartCoroutine(ThreatIncreaseRoutine());
        spawnRoutine = StartCoroutine(SpawnCycleRoutine());
        if (guaranteeTimedBoulder)
            boulderRoutine = StartCoroutine(BoulderRoutine());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null) { StopCoroutine(spawnRoutine); spawnRoutine = null; }
        if (threatRoutine != null) { StopCoroutine(threatRoutine); threatRoutine = null; }
        if (boulderRoutine != null) { StopCoroutine(boulderRoutine); boulderRoutine = null; }
    }

    private void Update()
    {
        // Update Inspector readout
        currentThreatLevel = gameThreatLevel;
        elapsedTime = Time.time - startTime;

        // Manual Boulder Spawn
        if (spawnBoulder)
        {
            spawnBoulder = false;
            SpawnGuaranteedBoulder();
        }
    }

    private IEnumerator ThreatIncreaseRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(threatIncreaseInterval);
            gameThreatLevel += threatIncreaseAmount;
            // enforce hard cap
            gameThreatLevel = Mathf.Min(gameThreatLevel, maxGameThreatCap);
        }
    }

    private IEnumerator BoulderRoutine()
    {
        // Wait before first guaranteed spawn? keep interval behavior but allow immediate if requested elsewhere
        while (true)
        {
            yield return new WaitForSeconds(guaranteeBoulderInterval);
            SpawnGuaranteedBoulder();
        }
    }

    private void SpawnGuaranteedBoulder()
    {
        if (spawnPoints.Count == 0) return;

        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Count)];
        if (sp == null) return;

        EnemyEntry boulderEntry = enemyPrefabs.Find(e => e != null && e.name.ToLower().Contains("boulder"));
        if (boulderEntry == null || boulderEntry.prefab == null) return;

        if (TryFindNavMeshSpawn(sp.position, spawnRadius, out Vector3 spawnPos))
        {
            spawnPos.y += spawnHeightOffset;
            Instantiate(boulderEntry.prefab, spawnPos, Quaternion.identity);
            Debug.Log("Boulder spawned (guaranteed).");
        }
    }

    private IEnumerator SpawnCycleRoutine()
    {
        // optional immediate first spawn (instead of waiting spawnProcessInterval)
        if (immediateFirstSpawn)
        {
            yield return null; // let the frame settle, then spawn immediately
            StartCoroutine(ProcessSpawnCycle()); // run one cycle immediately (batched)
        }
        else
        {
            // if not immediate, wait one full interval before first cycle (legacy behavior)
            yield return new WaitForSeconds(spawnProcessInterval);
        }

        while (true)
        {
            yield return new WaitForSeconds(spawnProcessInterval);
            StartCoroutine(ProcessSpawnCycle());
        }
    }

    // Single spawn request: chosen entry + world position
    private struct SpawnRequest
    {
        public EnemyEntry entry;
        public Vector3 position;
    }

    private IEnumerator ProcessSpawnCycle()
    {
        if (spawnPoints.Count == 0 || enemyPrefabs.Count == 0) yield break;

        float timeSinceStart = Time.time - startTime;
        int targetThreat = Mathf.Min(gameThreatLevel, maxGameThreatCap);

        List<EnemyEntry> eligible = new List<EnemyEntry>();
        foreach (var e in enemyPrefabs)
        {
            if (e == null || e.prefab == null) continue;
            // use time-since-game-start for minSpawnTime checks (bugfix)
            if (timeSinceStart >= e.minSpawnTime) eligible.Add(e);
        }

        if (eligible.Count == 0) yield break;

        // compute total weight (temporary local copy)
        int totalWeight = 0;
        foreach (var e in eligible) totalWeight += Mathf.Max(0, e.weight);

        // Determine per-entry maximum allowed spawns this cycle (proportional)
        Dictionary<EnemyEntry, int> allowedCounts = new Dictionary<EnemyEntry, int>();
        foreach (var e in eligible)
        {
            float proportion = totalWeight > 0 ? (float)Mathf.Max(0, e.weight) / totalWeight : 1f / eligible.Count;
            int allowed = Mathf.Max(1, Mathf.CeilToInt(proportion * targetThreat * proportionalSpawnFactor));
            allowedCounts[e] = Mathf.Min(allowed, maxSpawnsThisCycle); // safety cap
        }

        // special-case: keep Boulder weight low but still allow at least 1 across cycles if present
        // We don't mutate original weight here; just reduce effective allowed count for boulder
        EnemyEntry boulderCandidate = eligible.Find(x => x.name.ToLower().Contains("boulder"));
        if (boulderCandidate != null)
        {
            // allow at most 1 per cycle by default (guaranteed boulder routine covers regular guaranteed spawns)
            allowedCounts[boulderCandidate] = Mathf.Min(allowedCounts[boulderCandidate], 1);
        }

        // Now choose spawns until we reach targetThreat or hit safety counter
        List<SpawnRequest> planned = new List<SpawnRequest>();
        Dictionary<EnemyEntry, int> spawnCounts = new Dictionary<EnemyEntry, int>();
        int accumulatedThreat = 0;
        int safetyCounter = 0;

        while (accumulatedThreat < targetThreat && safetyCounter < maxSpawnsThisCycle)
        {
            safetyCounter++;

            // Build local eligible subset that still has available allowedCount
            List<EnemyEntry> selectable = new List<EnemyEntry>();
            foreach (var e in eligible)
            {
                int used = spawnCounts.ContainsKey(e) ? spawnCounts[e] : 0;
                if (used < allowedCounts[e]) selectable.Add(e);
            }

            if (selectable.Count == 0) break;

            // Weighted choose among 'selectable' without mutating their weights
            EnemyEntry chosen = ChooseWeighted(selectable);

            if (chosen == null) break;

            // find spawn location
            Transform sp = spawnPoints[Random.Range(0, spawnPoints.Count)];
            if (sp == null) continue;

            if (!TryFindNavMeshSpawn(sp.position, spawnRadius, out Vector3 spawnPos))
            {
                // couldn't find a position this attempt; continue loop (safetyCounter will limit)
                continue;
            }

            spawnPos.y += spawnHeightOffset;

            // add to planned list
            planned.Add(new SpawnRequest { entry = chosen, position = spawnPos });

            // increment counts
            spawnCounts.TryGetValue(chosen, out int cur);
            spawnCounts[chosen] = cur + 1;

            accumulatedThreat += Mathf.Max(1, chosen.threatValue);
        }

        // If nothing planned, exit
        if (planned.Count == 0) yield break;

        // Start the batched spawn coroutine that spreads spawns over up to spawnBatchDuration seconds
        yield return StartCoroutine(SpawnBatch(planned));
    }

    private IEnumerator SpawnBatch(List<SpawnRequest> planned)
    {
        if (planned == null || planned.Count == 0) yield break;

        float batchDuration = Mathf.Max(0f, spawnBatchDuration);
        float interval = planned.Count > 0 ? batchDuration / planned.Count : 0f;
        interval = Mathf.Clamp(interval, minBatchInterval, Mathf.Max(minBatchInterval, batchDuration));
        // if batchDuration is 0, interval will be minBatchInterval to avoid zero-wait (but that will still be short)
        if (batchDuration <= 0f) interval = minBatchInterval;

        for (int i = 0; i < planned.Count; i++)
        {
            var r = planned[i];
            if (r.entry != null && r.entry.prefab != null)
            {
                Instantiate(r.entry.prefab, r.position, Quaternion.identity);
            }

            // spread the spawns: last spawn doesn't need to wait after it
            if (i < planned.Count - 1)
                yield return new WaitForSeconds(interval);
            else
                yield return null;
        }
    }

    /// <summary>
    /// Chooses a weighted EnemyEntry from the provided list. Returns null if list is empty.
    /// This does NOT mutate the original list or entries.
    /// </summary>
    private EnemyEntry ChooseWeighted(List<EnemyEntry> list)
    {
        if (list == null || list.Count == 0) return null;

        int totalWeight = 0;
        foreach (var e in list) totalWeight += Mathf.Max(0, e.weight);

        if (totalWeight <= 0) return list[Random.Range(0, list.Count)];

        int r = Random.Range(0, totalWeight);
        int acc = 0;
        foreach (var e in list)
        {
            acc += Mathf.Max(0, e.weight);
            if (r < acc) return e;
        }
        return list[list.Count - 1];
    }

    private bool TryFindNavMeshSpawn(Vector3 center, float radius, out Vector3 result)
    {
        for (int attempt = 0; attempt < maxPositionAttempts; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            Vector3 candidate = center + new Vector3(offset.x, 0f, offset.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (spawnPoints != null && spawnPoints.Count > 0 && spawnPoints[0] != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(spawnPoints[0].position, spawnRadius);
        }
    }
#endif
}

/// <summary>
/// Simple ReadOnly attribute for Inspector fields.
/// </summary>
public class ReadOnlyAttribute : PropertyAttribute { }

#if UNITY_EDITOR
[UnityEditor.CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
public class ReadOnlyDrawer : UnityEditor.PropertyDrawer
{
    public override void OnGUI(Rect position, UnityEditor.SerializedProperty property, GUIContent label)
    {
        GUI.enabled = false;
        UnityEditor.EditorGUI.PropertyField(position, property, label);
        GUI.enabled = true;
    }
}
#endif
