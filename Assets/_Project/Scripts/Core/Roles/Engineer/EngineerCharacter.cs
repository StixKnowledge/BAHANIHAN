using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class EngineerCharacter : BaseCharacter
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Ground Detection Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayerMask;

    [Header("Wood Settings")]
    [SerializeField] private int woodCapacity = 3;
    [SerializeField] private int currentWoodCount = 0;

    [Header("Building Settings")]
    [SerializeField] private float buildCooldown = 1.0f;
    private float nextBuildTime = 0f;

    [Header("Raycast & Building Settings")]
    [SerializeField] private float raycastRotationSpeed = 90f;
    [SerializeField] private float raycastDistance = 2.5f;
    [SerializeField] private LayerMask rooftopLayerMask;
    [SerializeField] private Key buildKey = Key.E;

    [Header("Player Raycast Visual")]
    [SerializeField] private LineRenderer raycastLine;
    [SerializeField] private float lineWidth = 0.05f;

    [Header("NPC Raycast Visual")]
    [SerializeField] private LineRenderer npcRaycastLine;
    [SerializeField] private float npcRaycastLineWidth = 0.05f;

    [Header("NPC AI Settings")]
    [SerializeField] private float npcStoppingDistance = 0.15f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private PlayerInputActions inputActions;
    private Vector2 raycastDirection = Vector2.right;

    // ============================================================
    // NPC AI VARIABLES
    // ============================================================

    private Rooftop[] npcRooftops;

    private int currentRooftopIndex = 0;

    private bool npcInitialized = false;

    private enum NPCState
    {
        BuildingBridge,
        MovingToRooftop,
        Finished
    }

    private NPCState npcState = NPCState.BuildingBridge;


    // ============================================================
    // AWAKE
    // ============================================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        // Initialize Input Actions
        inputActions = new PlayerInputActions();

        // --------------------------------------------------------
        // PLAYER RAYCAST LINE
        // --------------------------------------------------------

        if (raycastLine != null)
        {
            raycastLine.positionCount = 2;
            raycastLine.startWidth = lineWidth;
            raycastLine.endWidth = lineWidth;

            raycastLine.useWorldSpace = true;

            raycastLine.startColor = Color.red;
            raycastLine.endColor = Color.red;
        }

        // --------------------------------------------------------
        // NPC RAYCAST LINE
        // --------------------------------------------------------

        if (npcRaycastLine != null)
        {
            npcRaycastLine.positionCount = 2;
            npcRaycastLine.startWidth = npcRaycastLineWidth;
            npcRaycastLine.endWidth = npcRaycastLineWidth;

            npcRaycastLine.useWorldSpace = true;

            npcRaycastLine.startColor = Color.red;
            npcRaycastLine.endColor = Color.red;
        }
    }


    // ============================================================
    // ENABLE / DISABLE
    // ============================================================

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }


    // ============================================================
    // UPDATE
    // ============================================================

    private void Update()
    {
        if (IsPlayerControlled)
        {
            HandlePlayerInput();
            HandleRaycastAndBuilding();
        }
        else
        {
            HandleNPCBehavior();
        }
    }


    // ============================================================
    // FIXED UPDATE
    // ============================================================

    private void FixedUpdate()
    {
        if (IsPlayerControlled && moveInput != Vector2.zero)
        {
            // Predict next position
            Vector2 movement =
                moveInput * moveSpeed * Time.fixedDeltaTime;

            Vector2 checkPos =
                groundCheck != null
                    ? (Vector2)groundCheck.position + movement
                    : rb.position + movement;

            // Verify if predicted position stays on Ground Layer
            bool isTargetOnGround =
                Physics2D.OverlapCircle(
                    checkPos,
                    groundRadius,
                    groundLayerMask
                );

            if (isTargetOnGround)
            {
                rb.MovePosition(rb.position + movement);
            }
        }
    }


    // ============================================================
    // PLAYER INPUT
    // DO NOT CHANGE
    // ============================================================

    private void HandlePlayerInput()
    {
        Vector2 input =
            inputActions.Player.Move.ReadValue<Vector2>();

        moveInput.x = input.x;
        moveInput.y = input.y;
    }


    // ============================================================
    // PLAYER RAYCAST AND BUILDING
    // DO NOT CHANGE
    // ============================================================

    private void HandleRaycastAndBuilding()
    {
        // Rotate the raycast direction clockwise independently
        raycastDirection = Quaternion.Euler(
            0f,
            0f,
            -raycastRotationSpeed * Time.deltaTime
        ) * raycastDirection;

        // Raycast using ONLY the independent direction
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            raycastDirection,
            raycastDistance,
            rooftopLayerMask
        );

        // Check if we are currently on cooldown
        bool isOnCooldown =
            Time.time < nextBuildTime;

        UpdateRaycastVisual(
            hit,
            isOnCooldown
        );

        if (isOnCooldown)
        {
            return;
        }

        if (hit.collider != null)
        {
            Rooftop targetRooftop =
                hit.collider.GetComponent<Rooftop>();

            if (targetRooftop != null)
            {
                BridgeSite bridgeSite =
                    targetRooftop.GetBridgeSite();

                if (bridgeSite != null &&
                    !bridgeSite.IsCompleted())
                {
                    // Cannot build if Engineer has no wood
                    if (currentWoodCount <= 0)
                    {
                        Debug.Log(
                            "No wood, wait for driver to deliver!"
                        );

                        return;
                    }

                    // Check for build key press
                    if (Keyboard.current != null &&
                        Keyboard.current[buildKey]
                            .wasPressedThisFrame)
                    {
                        nextBuildTime =
                            Time.time + buildCooldown;

                        TryBuildBridge(bridgeSite);
                    }
                }
            }
        }
    }


    // ============================================================
    // PLAYER RAYCAST VISUAL
    // DO NOT CHANGE
    // ============================================================

    private void UpdateRaycastVisual(
        RaycastHit2D hit,
        bool isOnCooldown)
    {
        if (raycastLine == null)
            return;

        Vector3 start = transform.position;
        Vector3 end;
        Color color;

        if (hit.collider != null)
        {
            end = hit.point;
        }
        else
        {
            end =
                start +
                (Vector3)raycastDirection.normalized *
                raycastDistance;
        }

        if (isOnCooldown)
        {
            color = Color.gray;
        }
        else if (hit.collider != null)
        {
            color = Color.green;
        }
        else
        {
            color = Color.red;
        }

        raycastLine.SetPosition(0, start);
        raycastLine.SetPosition(1, end);

        raycastLine.startColor = color;
        raycastLine.endColor = color;
    }


    // ============================================================
    // NPC INITIALIZATION
    // ============================================================

    protected override void SetupNPCAI()
    {
        base.SetupNPCAI();

        FindTeamRooftops();
    }


    private void FindTeamRooftops()
    {
        Rooftop[] allRooftops =
            FindObjectsByType<Rooftop>(
                FindObjectsSortMode.None
            );

        List<Rooftop> teamRooftops =
            new List<Rooftop>();

        foreach (Rooftop rooftop in allRooftops)
        {
            if (rooftop == null)
                continue;

            // Only use rooftops belonging to this Engineer's team.
            if (rooftop.GetTeam() == CharacterTeam)
            {
                teamRooftops.Add(rooftop);
            }
        }

        // Sort rooftops according to evacuation order.
        teamRooftops.Sort(
            (a, b) =>
                a.GetEvacuationOrder()
                    .CompareTo(
                        b.GetEvacuationOrder()
                    )
        );

        npcRooftops =
            teamRooftops.ToArray();

        currentRooftopIndex = 0;

        npcInitialized = true;

        if (npcRooftops.Length == 0)
        {
            npcState = NPCState.Finished;

            Debug.Log(
                $"Engineer ({CharacterTeam}) " +
                "found no rooftops."
            );
        }
        else
        {
            // Engineer starts from the ground.
            //
            // First task:
            // Build the bridge for the first rooftop.
            npcState = NPCState.BuildingBridge;

            Debug.Log(
                $"Engineer ({CharacterTeam}) found " +
                $"{npcRooftops.Length} rooftop(s)."
            );
        }
    }


    // ============================================================
    // NPC BEHAVIOR
    // ============================================================

    private void HandleNPCBehavior()
    {
        if (!npcInitialized)
            return;

        if (npcRooftops == null || npcRooftops.Length == 0)
        {
            npcState = NPCState.Finished;
            DisableNPCRaycastVisual();
            return;
        }

        if (currentRooftopIndex >= npcRooftops.Length)
        {
            npcState = NPCState.Finished;
            DisableNPCRaycastVisual();
            return;
        }

        Rooftop currentRooftop = npcRooftops[currentRooftopIndex];

        if (currentRooftop == null)
        {
            MoveToNextRooftop();
            return;
        }

        BridgeSite bridgeSite = currentRooftop.GetBridgeSite();


        // ============================================================
        // BUILD CURRENT ROOFTOP'S BRIDGE
        // ============================================================

        if (npcState == NPCState.BuildingBridge)
        {
            if (bridgeSite == null)
            {
                DisableNPCRaycastVisual();

                Debug.LogWarning(
                    $"Rooftop '{currentRooftop.name}' has no BridgeSite."
                );

                return;
            }

            // --------------------------------------------------------
            // Bridge is already complete.
            // Move to EngineerWaypoint.
            // --------------------------------------------------------

            if (bridgeSite.IsCompleted())
            {
                DisableNPCRaycastVisual();

                npcState = NPCState.MovingToRooftop;

                return;
            }

            // ========================================================
            // ROTATE NPC RAYCAST
            // Same rotation behavior as the player raycast.
            // ========================================================

            raycastDirection = Quaternion.Euler(
                0f,
                0f,
                -raycastRotationSpeed * Time.deltaTime
            ) * raycastDirection;


            // ========================================================
            // NPC RAYCAST
            // ========================================================

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                raycastDirection,
                raycastDistance,
                rooftopLayerMask
            );


            // ========================================================
            // NPC RAYCAST VISUAL
            // ========================================================

            bool isOnCooldown = Time.time < nextBuildTime;

            UpdateNPCRaycastVisual(
                hit,
                isOnCooldown
            );


            // ========================================================
            // NO WOOD
            // ========================================================

            if (currentWoodCount <= 0)
            {
                return;
            }


            // ========================================================
            // NOTHING HIT
            // ========================================================

            if (hit.collider == null)
            {
                return;
            }


            // ========================================================
            // CHECK WHAT THE RAYCAST HIT
            // ========================================================

            Rooftop detectedRooftop =
                hit.collider.GetComponentInParent<Rooftop>();

            if (detectedRooftop == null)
            {
                return;
            }


            // ========================================================
            // ONLY BUILD IF CURRENT ROOFTOP WAS HIT
            // ========================================================

            if (detectedRooftop != currentRooftop)
            {
                return;
            }


            // ========================================================
            // COOLDOWN
            // ========================================================
            //
            // Do not build while cooldown is active.
            // ========================================================

            if (isOnCooldown)
            {
                return;
            }


            // ========================================================
            // CURRENT ROOFTOP DETECTED
            // ========================================================
            //
            // Now the Engineer is allowed to build.
            // ========================================================

            nextBuildTime = Time.time + buildCooldown;

            TryBuildBridge(bridgeSite);

            return;

        }


        // ============================================================
        // MOVE TO CURRENT ROOFTOP'S ENGINEER WAYPOINT
        // ============================================================

        if (npcState == NPCState.MovingToRooftop)
        {
            // --------------------------------------------------------
            // SAFETY CHECK
            //
            // Never move to the EngineerWaypoint if the bridge
            // is not actually completed.
            // --------------------------------------------------------

            if (bridgeSite == null ||
                !bridgeSite.IsCompleted())
            {
                npcState = NPCState.BuildingBridge;
                return;
            }


            Transform engineerWaypoint =
                currentRooftop.GetEngineerWaypoint();


            if (engineerWaypoint == null)
            {
                Debug.LogWarning(
                    $"Rooftop '{currentRooftop.name}' " +
                    "has no EngineerWaypoint."
                );

                return;
            }


            // --------------------------------------------------------
            // MOVE ONLY TOWARD ENGINEER WAYPOINT
            // --------------------------------------------------------

            float distance =
                Vector2.Distance(
                    rb.position,
                    engineerWaypoint.position
                );


            if (distance <= npcStoppingDistance)
            {
                // Engineer reached the EngineerWaypoint.
                //
                // DO NOT follow pathWaypoints.
                //
                // Go to the next rooftop.
                MoveToNextRooftop();

                return;
            }


            Vector2 direction =
                (
                    (Vector2)engineerWaypoint.position -
                    rb.position
                ).normalized;


            rb.MovePosition(
                rb.position +
                direction *
                moveSpeed *
                Time.deltaTime
            );

            return;
        }


        // ============================================================
        // FINISHED
        // ============================================================

        if (npcState == NPCState.Finished)
        {
            DisableNPCRaycastVisual();
        }
    }


    // ============================================================
    // MOVE TO NEXT ROOFTOP
    // ============================================================

    private void MoveToNextRooftop()
    {
        currentRooftopIndex++;

        if (currentRooftopIndex >=
            npcRooftops.Length)
        {
            npcState =
                NPCState.Finished;

            DisableNPCRaycastVisual();

            Debug.Log(
                $"Engineer ({CharacterTeam}) " +
                "completed all assigned rooftops."
            );
        }
        else
        {
            // IMPORTANT:
            //
            // The next rooftop must have its bridge completed
            // before the Engineer can move to that rooftop's
            // EngineerWaypoint.
            //
            // Therefore, start by building the next bridge.
            npcState =
                NPCState.BuildingBridge;
        }
    }


    // ============================================================
    // NPC RAYCAST VISUAL
    // ============================================================

    private void UpdateNPCRaycastVisual(
    RaycastHit2D hit,
    bool isOnCooldown)
    {
        if (npcRaycastLine == null)
            return;

        Vector3 start = transform.position;
        Vector3 end;
        Color color;

        // --------------------------------------------------------
        // Determine raycast endpoint.
        // --------------------------------------------------------

        if (hit.collider != null)
        {
            end = hit.point;
        }
        else
        {
            end =
                start +
                (Vector3)raycastDirection.normalized *
                raycastDistance;
        }


        // --------------------------------------------------------
        // Determine color.
        //
        // Same behavior as player's UpdateRaycastVisual().
        // --------------------------------------------------------

        if (isOnCooldown)
        {
            color = Color.gray;
        }
        else if (hit.collider != null)
        {
            color = Color.green;
        }
        else
        {
            color = Color.red;
        }


        // --------------------------------------------------------
        // Update LineRenderer.
        // --------------------------------------------------------

        npcRaycastLine.SetPosition(0, start);
        npcRaycastLine.SetPosition(1, end);

        npcRaycastLine.startColor = color;
        npcRaycastLine.endColor = color;

        npcRaycastLine.enabled = true;
    }




    private void DisableNPCRaycastVisual()
    {
        if (npcRaycastLine != null)
        {
            npcRaycastLine.enabled = false;
        }
    }


    // ============================================================
    // WOOD
    // ============================================================

    public int GetCurrentWood()
    {
        return currentWoodCount;
    }


    public int GetAvailableWoodCapacity()
    {
        return woodCapacity - currentWoodCount;
    }


    public void AddWood(int amount)
    {
        currentWoodCount =
            Mathf.Clamp(
                currentWoodCount + amount,
                0,
                woodCapacity
            );

        Debug.Log(
            $"Engineer wood: " +
            $"{currentWoodCount}/{woodCapacity}"
        );
    }


    // ============================================================
    // BUILD BRIDGE
    // ============================================================

    private void TryBuildBridge(
        BridgeSite bridgeSite)
    {
        if (currentWoodCount <= 0)
        {
            Debug.Log(
                "Cannot build bridge. " +
                "Engineer has no wood."
            );

            return;
        }

        // Add wood to bridge site.
        bool success =
            bridgeSite.AddWood();

        if (success)
        {
            currentWoodCount--;

            Debug.Log(
                $"Wood used to build bridge. " +
                $"Remaining wood: {currentWoodCount}"
            );
        }
    }
}
