using UnityEngine;
using UnityEngine.InputSystem;

public class ThrowerCharacter : BaseCharacter
{
    [Header("Throw Sweep Settings")]
    [SerializeField] private float sweepArc = 90f;
    [SerializeField] private float sweepSpeed = 90f;
    [SerializeField] private Vector2 baseDirection = Vector2.up;

    private Vector2 currentThrowDirection;

    [Header("Throw Visualizer")]
    [SerializeField] private LineRenderer throwLine;
    [SerializeField] private float throwLineWidth = 0.05f;
    [SerializeField] private float throwLineDistance = 5f;
    [SerializeField] private Color readyColor = Color.cyan;
    [SerializeField] private Color cooldownColor = Color.gray;

    [Header("Supply Throwing Settings")]
    [SerializeField] private GameObject supplyPrefab;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float throwCooldown = 1.0f;

    [Header("AI Sweep Settings")]
    [SerializeField] private bool aiUsesSweep = true;

    [Tooltip("How close the sweep direction needs to be to the target before throwing.")]
    [SerializeField] private float aiAimTolerance = 10f;

    [Tooltip("If enabled, the AI will only throw when the sweep is pointing toward the target.")]
    [SerializeField] private bool waitForSweep = true;

    [SerializeField] private float aiThinkInterval = 0.25f;
    [SerializeField] private float aiThrowRange = 7f;
    // [SerializeField] private float aiAimTolerance = 15f;
    // [SerializeField] private float aiReactionDelay = 0.15f;

    [Tooltip("If enabled, the AI will lead moving targets.")]
    [SerializeField] private bool predictTargetMovement = true;

    [Tooltip("How far ahead the AI predicts the target's movement.")]
    [SerializeField] private float predictionTime = 0.25f;

    [Tooltip("AI will only throw if there is a clear line of sight.")]
    [SerializeField] private bool requireLineOfSight = true;

    [SerializeField] private LayerMask obstacleMask;


    private float lastThrowTime;
    private float nextAIThinkTime;
    private float aiTargetAcquiredTime;

    private CitizenHealth currentTarget;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        if (throwLine != null)
        {
            throwLine.startWidth = throwLineWidth;
            throwLine.endWidth = throwLineWidth;
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        if (IsPlayerControlled)
        {
            HandlePlayerThrow();
        }
        else
        {
            HandleAIThrow();
        }
    }

    // =========================================================
    // PLAYER
    // =========================================================

    private void HandlePlayerThrow()
    {
        float halfArc = sweepArc / 2f;

        float currentAngle =
            Mathf.PingPong(Time.time * sweepSpeed, sweepArc)
            - halfArc;

        Vector2 teamBaseDirection = (CharacterTeam == Team.Blue) ? Vector2.right : Vector2.left;

        currentThrowDirection =
            Quaternion.Euler(0f, 0f, currentAngle) * teamBaseDirection;

        bool isOnCooldown =
            Time.time < lastThrowTime + throwCooldown;

        UpdateThrowVisual(isOnCooldown);

        if (inputActions.Player.Attack.WasPressedThisFrame() &&
            !isOnCooldown)
        {
            ThrowSupply(currentThrowDirection);
        }
    }

    // =========================================================
    // AI
    // =========================================================
    private void HandleAIThrow()
    {
        // Calculate the same sweeping direction used by the player.
        float halfArc = sweepArc / 2f;

        float currentAngle =
            Mathf.PingPong(Time.time * sweepSpeed, sweepArc)
            - halfArc;

        Vector2 teamBaseDirection = (CharacterTeam == Team.Blue) ? Vector2.right : Vector2.left;
        currentThrowDirection =
            Quaternion.Euler(
                0f,
                0f,
                currentAngle
            ) * teamBaseDirection;

        // Check cooldown.
        bool isOnCooldown =
            Time.time < lastThrowTime + throwCooldown;

        // Show the AI's current throw direction.
        UpdateThrowVisual(isOnCooldown);

        // Think periodically.
        if (Time.time >= nextAIThinkTime)
        {
            nextAIThinkTime =
                Time.time + aiThinkInterval;

            EvaluateAITarget();
        }

        // No target.
        if (currentTarget == null)
            return;

        // Can't throw yet.
        if (isOnCooldown)
            return;

        // Check range.
        if (!IsTargetInRange())
        {
            currentTarget = null;
            return;
        }

        // Check line of sight.
        if (requireLineOfSight && !HasLineOfSight())
            return;

        // If sweep is disabled, throw directly at target.
        if (!aiUsesSweep)
        {
            Vector2 directDirection =
                CalculateAITargetDirection();

            if (directDirection != Vector2.zero)
            {
                ThrowSupply(directDirection);
                currentTarget = null;
            }

            return;
        }

        // Wait until the sweep is pointing toward target.
        if (waitForSweep)
        {
            Vector2 targetDirection =
                CalculateAITargetDirection();

            float angle =
                Vector2.Angle(
                    currentThrowDirection.normalized,
                    targetDirection.normalized
                );

            if (angle > aiAimTolerance)
                return;
        }

        // Throw using the CURRENT sweep direction.
        ThrowSupply(
            currentThrowDirection.normalized
        );

        currentTarget = null;
    }

    private void EvaluateAITarget()
    {
        CitizenHealth newTarget = FindBestAITarget();

        if (newTarget != currentTarget)
        {
            currentTarget = newTarget;

            if (currentTarget != null)
            {
                aiTargetAcquiredTime = Time.time;
            }
        }
    }

    // =========================================================
    // AI TARGET SELECTION
    // =========================================================

    private CitizenHealth FindBestAITarget()
    {
        CitizenHealth[] allCitizens =
            FindObjectsByType<CitizenHealth>(FindObjectsSortMode.None);

        CitizenHealth lowestHealthCitizen = null;
        float lowestHealth = float.MaxValue;

        Vector3 origin =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        foreach (CitizenHealth citizen in allCitizens)
        {
            if (citizen == null)
                continue;

            if (citizen.IsLost())
                continue;

            float distance =
                Vector2.Distance(
                    origin,
                    citizen.transform.position
                );

            // Ignore citizens outside throwing range.
            if (distance > aiThrowRange)
                continue;

            float health = citizen.GetCurrentHealth();

            // ONLY compare health.
            if (health < lowestHealth)
            {
                lowestHealth = health;
                lowestHealthCitizen = citizen;
            }
        }

        return lowestHealthCitizen;
    }

    // =========================================================
    // AI AIMING
    // =========================================================

    private Vector2 CalculateAITargetDirection()
    {
        if (currentTarget == null)
            return Vector2.zero;

        Vector3 origin =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        Vector2 targetPosition =
            currentTarget.transform.position;

        // Optional movement prediction.
        if (predictTargetMovement)
        {
            Rigidbody2D targetRb =
                currentTarget.GetComponent<Rigidbody2D>();

            if (targetRb != null)
            {
                targetPosition +=
                    targetRb.linearVelocity * predictionTime;
            }
        }

        Vector2 direction =
            targetPosition - (Vector2)origin;

        if (direction.sqrMagnitude <= 0.001f)
            return Vector2.zero;

        return direction.normalized;
    }

    // =========================================================
    // RANGE
    // =========================================================

    private bool IsTargetInRange()
    {
        if (currentTarget == null)
            return false;

        Vector3 origin =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        float distance =
            Vector2.Distance(
                origin,
                currentTarget.transform.position
            );

        return distance <= aiThrowRange;
    }

    // =========================================================
    // LINE OF SIGHT
    // =========================================================

    private bool HasLineOfSight()
    {
        if (currentTarget == null)
            return false;

        Vector3 origin =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        Vector3 target =
            currentTarget.transform.position;

        Vector2 direction =
            target - origin;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return true;

        RaycastHit2D hit =
            Physics2D.Raycast(
                origin,
                direction.normalized,
                distance,
                obstacleMask
            );

        return hit.collider == null;
    }

    // =========================================================
    // VISUALIZER
    // =========================================================

    private void UpdateThrowVisual(bool isOnCooldown)
    {
        if (throwLine == null)
            return;

        Vector3 start =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        Vector3 end =
            start +
            (Vector3)currentThrowDirection.normalized *
            throwLineDistance;

        Color lineColor =
            isOnCooldown
                ? cooldownColor
                : readyColor;

        throwLine.SetPosition(0, start);
        throwLine.SetPosition(1, end);

        throwLine.startColor = lineColor;
        throwLine.endColor = lineColor;
    }

    // =========================================================
    // THROW
    // =========================================================

    private void ThrowSupply(Vector2 direction)
    {
        lastThrowTime = Time.time;

        Vector3 spawnPos =
            throwPoint != null
                ? throwPoint.position
                : transform.position;

        GameObject proj =
            Instantiate(
                supplyPrefab,
                spawnPos,
                Quaternion.identity
            );

        SupplyProjectile supply =
            proj.GetComponent<SupplyProjectile>();

        if (supply != null)
        {
            supply.Launch(direction, CharacterTeam);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            aiThrowRange
        );
    }
}