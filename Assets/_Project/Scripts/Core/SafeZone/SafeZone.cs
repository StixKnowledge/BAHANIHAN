using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SafeZone : MonoBehaviour
{
    [Header("Team Settings")]
    [SerializeField] private Team assignedTeam = Team.Blue;
    // [Header("Scoring Settings")]
    // [SerializeField] private int baseRescuePoints = 10;

    private int rescuedCount = 0;
    private int totalScore = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Citizen citizen = other.GetComponent<Citizen>();

        if (citizen != null)
        {
            Debug.Log("Citizen at SAFE ZONE");

            if (!citizen.IsRescued() && !citizen.IsLost())
            {
                Debug.Log("Processing rescue citizen");
                ProcessRescue(citizen);
            }
            // Ensure only citizens matching this Safe Zone's team are processed
            if (citizen != null && citizen.GetTeam() == assignedTeam && !citizen.IsRescued() && !citizen.IsLost())
            {
                ProcessRescue(citizen);
            }
        }
    }

    private void ProcessRescue(Citizen citizen)
    {
        // rescuedCount++;
        // int earnedPoints = baseRescuePoints;

        // Debug.Log($"Citizen rescued! +{earnedPoints} points.");
        // Award bonus points for high health

        // totalScore += earnedPoints;

        MatchTracker.Instance?.TrackRescue(assignedTeam);

        // Debug.Log($"Total Rescued: {rescuedCount} | Total Score: {totalScore}");
        citizen.MarkAsRescued();
        Destroy(citizen.gameObject, 5f); // Remove citizen after brief delay
    }

    public Team GetTeam() => assignedTeam;
    public int GetRescuedCount() => rescuedCount;
    public int GetTotalScore() => totalScore;
}