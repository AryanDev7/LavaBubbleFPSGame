using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossBoulderSpawner : MonoBehaviour
{
    [Header("Slime Settings")]
    [Tooltip("Prefab of the slime to spawn.")]
    public GameObject slimePrefab;

    [Tooltip("Number of slimes to spawn.")]
    public int slimeCount = 2;

    [Tooltip("Radius around the boss where slimes will spawn.")]
    public float spawnRadius = 3f;

    [Tooltip("Attempts for finding a valid NavMesh position.")]
    public int maxPositionAttempts = 8;

    [Tooltip("Distance NavMesh.SamplePosition will search.")]
    public float navMeshSampleDistance = 5f;

    [Tooltip("Height offset for spawn position.")]
    public float spawnHeightOffset = 0.5f;

    /// <summary>
    /// Call this method to spawn slimes around the boss.
    /// </summary>
    public void SpawnMinions()
    {
        if (slimePrefab == null)
        {
            Debug.LogWarning("Slime prefab not assigned in BossBoulderSpawner.");
            return;
        }

        for (int i = 0; i < slimeCount; i++)
        {
            Vector3 spawnPos;
            if (TryFindNavMeshSpawn(transform.position, spawnRadius, out spawnPos))
            {
                spawnPos.y += spawnHeightOffset;
                Instantiate(slimePrefab, spawnPos, Quaternion.identity);
                Debug.Log($"Slime spawned near Boss Boulder at {spawnPos}.");
            }
        }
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

        result = center; // fallback to boss position
        return false;
    }
}
