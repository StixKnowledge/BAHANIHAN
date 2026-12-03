using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class DriverCharacter : BaseCharacter
{
    [Header("Boat Settings")]
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float turnSpeed = 180f;
    [SerializeField] private float drag = 1f;

    [Header("Resource Settings")]
    [SerializeField] private int maxWoodCapacity = 3; // Max limit per GDD
    [SerializeField] private int currentWoodCount = 0;

    [Header("NPC Settings")]
    [SerializeField] private float npcMoveSpeed = 3f;
    [SerializeField] private float npcStopThreshold = 1.5f;

    private Rigidbody2D rb;
    private float moveInput;
    private float turnInput;
    private PlayerInputActions inputActions;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = drag; // Smooth water resistance
        rb.gravityScale = 0f; // 2D top-down environment

        inputActions = new PlayerInputActions();
    }
    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        if (IsPlayerControlled)
        {
            HandlePlayerInput();
        }
        else
        {
            HandleNPCBehavior();
        }
    }

    private void FixedUpdate()
    {
        if (IsPlayerControlled)
        {
            // Apply boat physics acceleration and steering
            rb.AddForce(transform.up * moveInput * acceleration);
            rb.MoveRotation(rb.rotation - turnInput * turnSpeed * Time.fixedDeltaTime);
        }
    }

    private void HandlePlayerInput()
    {
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();

        moveInput = input.y;
        turnInput = input.x;
    }

    private void HandleNPCBehavior()
    {
        // Simple AI: Search for nearest wood if inventory isn't full
        if (currentWoodCount < maxWoodCapacity)
        {
            Wood nearestWood = FindNearestWood();
            if (nearestWood != null)
            {
                Vector2 direction = ((Vector2)nearestWood.transform.position - rb.position).normalized;
                rb.MovePosition(rb.position + direction * npcMoveSpeed * Time.deltaTime);

                // Rotate boat towards target
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                rb.rotation = Mathf.LerpAngle(rb.rotation, angle, Time.deltaTime * 5f);
            }
        }
        else
        {
            EngineerCharacter engineer = FindNearestTeammateEngineer();
            if (engineer != null)
            {
                Vector2 direction = (Vector2)engineer.transform.position - rb.position;
                float distance = direction.magnitude;

                // Only move if NPC is farther than the stopping distance
                if (distance > npcStopThreshold)
                {
                    direction.Normalize();

                    rb.MovePosition(
                        rb.position + direction * npcMoveSpeed * Time.deltaTime
                    );

                    // Rotate boat towards target
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                    rb.rotation = Mathf.LerpAngle(
                        rb.rotation,
                        angle,
                        Time.deltaTime * 5f
                    );
                }

            }
        }
    }
    private EngineerCharacter FindNearestTeammateEngineer()
    {
        EngineerCharacter[] allEngineers =
            FindObjectsByType<EngineerCharacter>(FindObjectsSortMode.None);

        EngineerCharacter closest = null;
        float minDistance = float.MaxValue;

        foreach (EngineerCharacter engineer in allEngineers)
        {
            // Only consider Engineers on the same team
            if (engineer.CharacterTeam != CharacterTeam)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                engineer.transform.position
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = engineer;
            }
        }

        return closest;
    }

    private Wood FindNearestWood()
    {
        Wood[] allWood = FindObjectsByType<Wood>(FindObjectsSortMode.None);
        Wood closest = null;
        float minDistance = float.MaxValue;

        foreach (Wood w in allWood)
        {
            float dist = Vector2.Distance(transform.position, w.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = w;
            }
        }
        return closest;
    }

    public bool TryCollectWood()
    {
        if (currentWoodCount < maxWoodCapacity)
        {
            currentWoodCount++;
            Debug.Log($"[{CharacterTeam} DRIVER - {gameObject.name}] Collected Wood! Current Wood: {currentWoodCount}/{maxWoodCapacity}");
            return true;
        }

        Debug.Log($"[{CharacterTeam} DRIVER - {gameObject.name}] Wood capacity full! Deliver to Engineer.");
        return false;
    }

    public int GetAvailableWoodCapacity()
    {
        return maxWoodCapacity - currentWoodCount;
    }

    public int DeliverWood(int amountToDeliver)
    {
        int delivered = Mathf.Min(currentWoodCount, amountToDeliver);

        currentWoodCount -= delivered;

        Debug.Log($"[{CharacterTeam} DRIVER - {gameObject.name}] Delivered Wood! Current Wood: {currentWoodCount}/{maxWoodCapacity}");
        return delivered;
    }

    public int GetCurrentWood() => currentWoodCount;
}