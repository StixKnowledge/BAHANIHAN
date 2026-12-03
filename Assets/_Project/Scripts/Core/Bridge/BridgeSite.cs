using UnityEngine;

public class BridgeSite : MonoBehaviour
{
    [Header("Team Alignment")]
    [SerializeField] private Team assignedTeam = Team.Blue;
    [Header("Bridge Settings")]
    [SerializeField] private int requiredWood = 3; // Default 3 wood for first bridge
    [SerializeField] private GameObject completedBridgeVisual;

    private int currentWoodCount = 0;
    private bool isCompleted = false;

    void Start()
    {
        completedBridgeVisual.SetActive(false);
    }
    public bool AddWood()
    {
        if (isCompleted) return false;

        currentWoodCount++;
        Debug.Log($"Wood added to {gameObject.name}: {currentWoodCount}/{requiredWood}");
        //DITO PWEDE YUNG ANIMATION

        if (currentWoodCount >= requiredWood)
        {
            CompleteBridge();
        }

        return true;
    }

    private void CompleteBridge()
    {
        isCompleted = true;
        MatchTracker.Instance?.TrackBridgeBuilt(assignedTeam);
        //PLUS POIMTS
        Debug.Log($"Bridge Completed: {gameObject.name}!");

        if (completedBridgeVisual != null)
        {
            completedBridgeVisual.SetActive(true);
        }
        // Trigger citizen evacuation on linked rooftop
        Rooftop rooftop = GetComponentInParent<Rooftop>();
        if (rooftop == null) rooftop = GetComponent<Rooftop>();

        if (rooftop != null)
        {
            rooftop.TriggerEvacuation();
        }
        // Change this GameObject to Ignore Raycast layer
        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    public bool IsCompleted() => isCompleted;
    public int GetRequiredWood() => requiredWood;
    public int GetCurrentWood() => currentWoodCount;
    public int GetRemainingWood() => requiredWood - currentWoodCount;
}