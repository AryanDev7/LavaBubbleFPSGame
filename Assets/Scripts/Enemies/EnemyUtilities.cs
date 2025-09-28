using UnityEngine;
using UnityEngine.AI;

public static class EnemyUtilities
{
    /// <summary>
    /// Returns player's transform or null if not found.
    /// </summary>
    public static Transform GetPlayerTransform()
    {
        var go = GameObject.FindWithTag("Player");
        return go ? go.transform : null;
    }

    /// <summary>
    /// Finds a random point on the navmesh within radius of center.
    /// Returns true and sets result if a point is found.
    /// </summary>
    public static bool RandomNavmeshLocation(Vector3 center, float radius, out Vector3 result)
    {
        for (int i = 0; i < 8; i++)
        {
            Vector3 randomPos = center + Random.insideUnitSphere * radius;
            randomPos.y = center.y; // prefer same height plane (we sample anyway)
            if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, radius, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = center;
        return false;
    }
}
