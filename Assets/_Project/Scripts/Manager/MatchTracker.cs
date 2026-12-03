using UnityEngine;

public class MatchTracker : MonoBehaviour
{
    public static MatchTracker Instance { get; private set; }

    [Header("Team Blue Metrics")]
    public int BlueRescued { get; private set; }
    public int BlueLost { get; private set; }
    public int BlueSuppliesDelivered { get; private set; }
    public int BlueBridgesBuilt { get; private set; }

    [Header("Team Red Metrics")]
    public int RedRescued { get; private set; }
    public int RedLost { get; private set; }
    public int RedSuppliesDelivered { get; private set; }
    public int RedBridgesBuilt { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void TrackRescue(Team team)
    {
        if (team == Team.Blue)
        {
            BlueRescued++;
        }
        else
        {
            RedRescued++;
        }
    }

    public void TrackCitizenLost(Team team)
    {
        if (team == Team.Blue) BlueLost++;
        else RedLost++;
    }

    public void TrackSupplyDelivered(Team team)
    {
        if (team == Team.Blue) BlueSuppliesDelivered++;
        else RedSuppliesDelivered++;
    }

    public void TrackBridgeBuilt(Team team)
    {
        if (team == Team.Blue) BlueBridgesBuilt++;
        else RedBridgesBuilt++;
    }
    public int GetTeamScore(Team team)
    {
        if (team == Team.Blue)
        {
            int score = (BlueRescued * 10) - (BlueLost * 10) + (BlueSuppliesDelivered * 1) + (BlueBridgesBuilt * 2);
            return Mathf.Max(0, score);
        }
        else
        {
            int score = (RedRescued * 10) - (RedLost * 10) + (RedSuppliesDelivered * 1) + (RedBridgesBuilt * 2);
            return Mathf.Max(0, score);
        }
    }
}