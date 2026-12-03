using System;
using UnityEngine;

public enum CitizenState
{
    Trapped,
    Evacuating,
    Rescued,
    Lost
}

[RequireComponent(typeof(Collider2D))]
public class Citizen : MonoBehaviour
{
    [Header("Team Alignment")]
    [SerializeField] private Team assignedTeam = Team.Blue;
    [Header("Evacuation Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Transform[] evacuationWaypoints; // Bridge & Safe Zone waypoints

    public CitizenState currentState = CitizenState.Trapped;
    private int currentWaypointIndex = 0;
    public event Action OnStartedEvacuating;


    private void Update()
    {
        if (currentState == CitizenState.Lost || currentState == CitizenState.Rescued) return;

        // Handle automated walking movement if evacuating
        if (currentState == CitizenState.Evacuating)
        {
            MoveAlongEvacuationPath();
        }
    }

    public void StartEvacuation(Transform[] waypoints)
    {
        if (currentState != CitizenState.Trapped) return;

        evacuationWaypoints = waypoints;
        currentWaypointIndex = 0;
        currentState = CitizenState.Evacuating;
        OnStartedEvacuating?.Invoke();

        Debug.Log($"Citizen began evacuating!");
    }

    private void MoveAlongEvacuationPath()
    {
        if (evacuationWaypoints == null || evacuationWaypoints.Length == 0) return;

        if (currentWaypointIndex >= evacuationWaypoints.Length)
            return;

        Transform targetWaypoint = evacuationWaypoints[currentWaypointIndex];

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetWaypoint.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= evacuationWaypoints.Length)
            {
                // Reached final waypoint
                Debug.Log("Reached final waypoint");
                currentState = CitizenState.Rescued;
            }
        }
    }

    public void MarkAsRescued()
    {
        currentState = CitizenState.Rescued;
    }
    public Team GetTeam() => assignedTeam;
    public bool IsLost() => currentState == CitizenState.Lost;
    public bool IsRescued() => currentState == CitizenState.Rescued;
    public CitizenState GetState() => currentState;

    // // Draw evacuation waypoints in the Unity Scene view
    // private void OnDrawGizmosSelected()
    // {
    //     if (evacuationWaypoints == null || evacuationWaypoints.Length == 0)
    //         return;

    //     for (int i = 0; i < evacuationWaypoints.Length; i++)
    //     {
    //         if (evacuationWaypoints[i] == null)
    //             continue;

    //         // Draw waypoint
    //         Gizmos.DrawWireSphere(
    //             evacuationWaypoints[i].position,
    //             waypointGizmoRadius
    //         );

    //         // Draw line to the next waypoint
    //         if (i < evacuationWaypoints.Length - 1 &&
    //             evacuationWaypoints[i + 1] != null)
    //         {
    //             Gizmos.DrawLine(
    //                 evacuationWaypoints[i].position,
    //                 evacuationWaypoints[i + 1].position
    //             );
    //         }
    //     }
    // }
}