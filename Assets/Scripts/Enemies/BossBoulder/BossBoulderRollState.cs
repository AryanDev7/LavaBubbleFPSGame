using UnityEngine;

public class BossRollState : BaseState
{
    private Vector3 moveDirection;
    private Vector3 targetPoint;
    private bool coolingDown = false;
    private float cooldownTimer = 0f;

    public override void Enter()
    {
        coolingDown = false;
        cooldownTimer = 0f;
        SetNewDirectionAndTarget();
    }

    public override void Perform()
    {
        var boss = enemy as BossBoulderEnemy;
        if (boss == null || boss.PlayerTransform == null || boss.rb == null) return;

        // use fixed delta time since this runs in FixedUpdate
        float dt = Time.fixedDeltaTime;

        // handle cooldown (pause) before retargeting
        if (coolingDown)
        {
            cooldownTimer += dt;
            if (cooldownTimer >= boss.cooldownDuration)
            {
                coolingDown = false;
                cooldownTimer = 0f;
                SetNewDirectionAndTarget();
            }
            return;
        }

        // horizontal vector to target
        Vector3 toTarget = targetPoint - boss.rb.position;
        toTarget.y = 0f;
        float distToTarget = toTarget.magnitude;

        // if already at target (tiny tolerance), start cooldown
        if (distToTarget <= 0.01f)
        {
            BeginCooldown(boss);
            return;
        }

        // keep move direction locked to the current target
        moveDirection = toTarget.normalized;

        // compute stopping distance for current speed (v^2 / (2 * decel))
        float stoppingDistance = (boss.moveSpeed * boss.moveSpeed) / (2f * Mathf.Max(0.0001f, boss.deceleration));

        // decide whether to accelerate or decelerate so we stop at the target
        bool shouldDecelerate = distToTarget <= stoppingDistance + 0.05f || distToTarget <= 0.5f;

        if (shouldDecelerate)
            boss.moveSpeed = Mathf.Max(boss.moveSpeed - boss.deceleration * dt, 0f);
        else
            boss.moveSpeed = Mathf.Min(boss.moveSpeed + boss.acceleration * dt, boss.maxSpeed);

        // movement distance this frame (based on horizontal speed)
        float movedDistance = boss.moveSpeed * dt;

        // clamp so we don't overshoot: if we'd move past the target, snap to it this physics step
        if (movedDistance >= distToTarget)
        {
            // Move precisely to the target and stop
            Vector3 targetPos = new Vector3(targetPoint.x, boss.rb.position.y, targetPoint.z);
            boss.rb.MovePosition(targetPos);
            // zero horizontal linear velocity; preserve vertical velocity
            boss.rb.linearVelocity = new Vector3(0f, boss.rb.linearVelocity.y, 0f);
            boss.moveSpeed = 0f;
            BeginCooldown(boss);
            return;
        }

        // If we will move at all this frame, check for obstacles using a SphereCast
        if (movedDistance > 0.0001f)
        {
            Vector3 origin = boss.rb.position + Vector3.up * boss.raycastOriginHeight;
            RaycastHit hit;

            // spherecast ahead for (movedDistance + skinWidth)
            float castDistance = movedDistance + boss.skinWidth;

            bool blocked = Physics.SphereCast(origin, boss.collisionRadius, moveDirection, out hit, castDistance, boss.collisionMask, QueryTriggerInteraction.Ignore);

            if (blocked)
            {
                // move only up to just before the hit (respect skinWidth)
                float travel = Mathf.Max(hit.distance - boss.skinWidth, 0f);
                if (travel > 0f)
                {
                    Vector3 newPos = boss.rb.position + moveDirection * travel;
                    boss.rb.MovePosition(newPos);
                }

                // Immediately stop and enter cooldown
                boss.moveSpeed = 0f;
                // zero horizontal linear velocity; preserve vertical velocity
                boss.rb.linearVelocity = new Vector3(0f, boss.rb.linearVelocity.y, 0f);
                BeginCooldown(boss);
                return;
            }
        }

        // no blocking obstacle: set rigidbody horizontal velocity and let physics move the body
        Vector3 desiredHorizontalVel = moveDirection * boss.moveSpeed;
        boss.rb.linearVelocity = new Vector3(desiredHorizontalVel.x, boss.rb.linearVelocity.y, desiredHorizontalVel.z);

        // NOTE: visual rotation is handled by SpinVisual reading rb.linearVelocity, so we DO NOT call RotateBoulder here.

        // after movement, if we've decelerated to stop, start cooldown
        if (shouldDecelerate && boss.moveSpeed <= 0.01f)
        {
            // make sure we truly stop
            boss.rb.linearVelocity = new Vector3(0f, boss.rb.linearVelocity.y, 0f);
            BeginCooldown(boss);
        }
    }

    public override void Exit()
    {
        // nothing special
    }

    private void SetNewDirectionAndTarget()
    {
        var boss = enemy as BossBoulderEnemy;
        if (boss == null || boss.PlayerTransform == null || boss.rb == null) return;

        // horizontal direction toward player
        Vector3 dir = boss.PlayerTransform.position - boss.rb.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f)
        {
            // player basically on top of boss: pick random horizontal direction
            float a = Random.Range(0f, Mathf.PI * 2f);
            dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
        }

        Vector3 origin = boss.rb.position + Vector3.up * boss.raycastOriginHeight;
        float distToPlayer = dir.magnitude;
        Vector3 dirNormalized = dir.normalized;

        bool playerBlocked = false;

        if (distToPlayer > 0.5f)
        {
            // check whether there is something between boss and player (use a spherecast to be conservative)
            float checkDistance = Mathf.Min(distToPlayer - boss.skinWidth, boss.rollTargetDistance);
            if (checkDistance > 0f)
            {
                if (Physics.SphereCast(origin, boss.collisionRadius, dirNormalized, out RaycastHit hit, checkDistance, boss.collisionMask, QueryTriggerInteraction.Ignore))
                {
                    playerBlocked = true;
                }
            }
        }

        if (!playerBlocked)
        {
            moveDirection = dirNormalized;
        }
        else
        {
            float baseAngle = Mathf.Atan2(dirNormalized.z, dirNormalized.x) * Mathf.Rad2Deg;
            bool found = false;
            for (int i = 0; i < boss.randomDirAttempts; i++)
            {
                float attemptAngle = baseAngle + Random.Range(-boss.maxBlockedAngleDeg, boss.maxBlockedAngleDeg);
                float rad = attemptAngle * Mathf.Deg2Rad;
                Vector3 candidate = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)).normalized;

                if (!Physics.SphereCast(origin, boss.collisionRadius, candidate, out RaycastHit candidateHit, boss.rollTargetDistance, boss.collisionMask, QueryTriggerInteraction.Ignore))
                {
                    moveDirection = candidate;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                moveDirection = dirNormalized; // fallback
            }
        }

        // set the target point at the fixed distance along the chosen horizontal direction
        targetPoint = boss.rb.position + moveDirection * boss.rollTargetDistance;
        targetPoint.y = boss.rb.position.y; // keep same Y to move parallel to ground

        // start accelerating from rest toward the target
        boss.moveSpeed = 0f;
    }

    private void BeginCooldown(BossBoulderEnemy boss)
    {
        boss.moveSpeed = 0f;
        coolingDown = true;
        cooldownTimer = 0f;
    }
}
