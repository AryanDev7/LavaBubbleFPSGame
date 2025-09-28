using UnityEngine;
using System.Collections;

public class FloatingRockAttackState : BaseState
{
    private float moveTimer;
    private float shotTimer;
    public override void Enter()
    {
        moveTimer = 0f;
        shotTimer = 0f;
    }

    public override void Perform()
    {

        var rock = enemy as FloatingRockEnemy;
        if (rock == null || rock.PlayerTransform == null) return;
        
        float distance = Vector3.Distance(rock.transform.position, rock.PlayerTransform.position);

        // Too close: retreat
        if (distance < rock.minDistanceFromPlayer)
        {
            Vector3 retreatDir = (rock.transform.position - rock.PlayerTransform.position).normalized;
            Vector3 retreatTarget = rock.transform.position + retreatDir * rock.roamRadius;
            rock.Agent.SetDestination(retreatTarget);
            return;
        }

        // Within comfort zone: stay, dart around occasionally
        if (distance <= rock.stopDistanceFromPlayer)
        {
            moveTimer += Time.deltaTime;
            shotTimer += Time.deltaTime;
            if (shotTimer > rock.fireRate)
            {
                Shoot();
            }
            if (moveTimer >= rock.dartInterval)
            {
                moveTimer = 0f;
                Vector3 dest;
                if (EnemyUtilities.RandomNavmeshLocation(rock.transform.position, rock.roamRadius, out dest))
                {
                    rock.Agent.SetDestination(dest);
                }
            }
            return; // Do not advance towards player
        }

        // Beyond comfort zone: move closer
        rock.Agent.SetDestination(rock.PlayerTransform.position);
    }

    public void Shoot()
    {
        var rock = enemy as FloatingRockEnemy;
        if (rock == null || rock.PlayerTransform == null) return;

        if (rock.shardBarrel == null)
        {
            Debug.LogError($"{rock.name}: shardBarrel is not assigned");
            return;
        }

        if (rock.shardPrefab == null)
        {
            Debug.LogError($"{rock.name}: shardPrefab is not assigned in the Inspector");
            return;
        }

        // Instantiate shard
        Vector3 spawnPos = rock.shardBarrel.position + rock.shardBarrel.forward * 0.5f;
        Vector3 shootDir = (rock.PlayerTransform.position - spawnPos).normalized;
        Quaternion spawnRot = Quaternion.LookRotation(shootDir);

        GameObject shard = GameObject.Instantiate(rock.shardPrefab, spawnPos, spawnRot);

        // Apply velocity if Rigidbody exists
        Rigidbody rb = shard.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = Quaternion.AngleAxis(Random.Range(-3f,3f),Vector3.up) * shootDir * 40f;
        }
        else
        {
            Debug.LogError("Shard prefab is missing a Rigidbody component");
        }

        Debug.Log("Shot Taken");
        shotTimer = 0f;
    }

    public override void Exit() { }
}
