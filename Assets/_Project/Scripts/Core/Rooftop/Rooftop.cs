using UnityEngine;

public class Rooftop : MonoBehaviour
{
    [Header("Team Settings")]
    [SerializeField] private Team assignedTeam = Team.Blue;

    [Header("Bridge Settings")]
    [SerializeField] private BridgeSite associatedBridgeSite;
    [SerializeField] private Citizen[] citizensOnRooftop;
    [SerializeField] private Transform[] pathWaypoints; // Path leading through bridge to Safe Zone

    [Header("Engineer AI Settings")]
    [SerializeField] private Transform engineerWaypoint;
    [SerializeField] private int evacuationOrder;

    public Transform GetEngineerWaypoint()
    {
        return engineerWaypoint;
    }

    public int GetEvacuationOrder()
    {
        return evacuationOrder;
    }

    public Transform[] GetPathWaypoints()
    {
        return pathWaypoints;
    }

    public Team GetTeam() => assignedTeam;

    [Header("Waypoint Gizmo Settings")]
    [SerializeField] private float waypointGizmoRadius = 0.25f;

    public void TriggerEvacuation()
    {
        foreach (Citizen citizen in citizensOnRooftop)
        {
            if (citizen != null && citizen.GetState() == CitizenState.Trapped)
            {
                citizen.StartEvacuation(pathWaypoints);
            }
        }
    }
    public BridgeSite GetBridgeSite()
    {
        return associatedBridgeSite;
    }

    // Draw evacuation waypoints in the Unity Scene view
    private void OnDrawGizmosSelected()
    {
        if (pathWaypoints == null || pathWaypoints.Length == 0)
            return;

        for (int i = 0; i < pathWaypoints.Length; i++)
        {
            if (pathWaypoints[i] == null)
                continue;

            // Draw waypoint
            Gizmos.DrawWireSphere(
                pathWaypoints[i].position,
                waypointGizmoRadius
            );

            // Draw line to the next waypoint
            if (i < pathWaypoints.Length - 1 &&
                pathWaypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    pathWaypoints[i].position,
                    pathWaypoints[i + 1].position
                );
            }
        }
    }
}