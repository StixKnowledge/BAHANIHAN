using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private GameObject hudPanel;
    [Header("Top Match HUD")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text floodStageText;

    [Header("Competitive Scores HUD")]
    [SerializeField] private TMP_Text blueTeamHUDText;
    [SerializeField] private TMP_Text redTeamHUDText;

    [Header("Role Panels")]
    [SerializeField] private GameObject driverHUDPanel;
    [SerializeField] private TMP_Text woodCarriedText;

    [SerializeField] private GameObject engineerHUDPanel;
    [SerializeField] private TMP_Text bridgeProgressText;

    [SerializeField] private GameObject throwerHUDPanel;
    [SerializeField] private TMP_Text supplyStatusText;


    private DriverCharacter playerDriver;
    private EngineerCharacter playerEngineer;
    private ThrowerCharacter playerThrower;

    private void Start()
    {
        GameRole role = RoleManager.Instance != null
            ? RoleManager.Instance.SelectedPlayerRole
            : GameRole.Driver;

        // Activate role-specific panel based on selected character
        driverHUDPanel.SetActive(role == GameRole.Driver);
        engineerHUDPanel.SetActive(role == GameRole.Engineer);
        throwerHUDPanel.SetActive(role == GameRole.Thrower);

        // Find reference specifically to the PLAYER-controlled role, not an NPC
        if (role == GameRole.Driver)
        {
            DriverCharacter[] allDrivers = FindObjectsByType<DriverCharacter>(FindObjectsSortMode.None);
            foreach (DriverCharacter driver in allDrivers)
            {
                if (driver.IsPlayerControlled)
                {
                    playerDriver = driver;
                    break;
                }
            }
        }

        if (role == GameRole.Engineer)
        {
            EngineerCharacter[] allEngineers = FindObjectsByType<EngineerCharacter>(FindObjectsSortMode.None);
            foreach (EngineerCharacter engineer in allEngineers)
            {
                if (engineer.IsPlayerControlled)
                {
                    playerEngineer = engineer;
                    break;
                }
            }
        }

        if (role == GameRole.Thrower)
        {
            ThrowerCharacter[] allThrowers = FindObjectsByType<ThrowerCharacter>(FindObjectsSortMode.None);
            foreach (ThrowerCharacter thrower in allThrowers)
            {
                if (thrower.IsPlayerControlled)
                {
                    playerThrower = thrower;
                    break;
                }
            }
        }
    }

    private void Update()
    {
        // 1. Update Match Header
        if (MatchTimer.Instance != null)
        {
            timerText.text = MatchTimer.Instance.GetFormattedTime();
            floodStageText.text = $"STAGE: {MatchTimer.Instance.GetCurrentStage().ToString().ToUpper()}";
        }

        if (MatchTracker.Instance != null)
        {
            blueTeamHUDText.text = $"BLUE TEAM\nRescued: {MatchTracker.Instance.BlueRescued}\nScore: {MatchTracker.Instance.GetTeamScore(Team.Blue)}";
            redTeamHUDText.text = $"RED TEAM\nRescued: {MatchTracker.Instance.RedRescued}\nScore: {MatchTracker.Instance.GetTeamScore(Team.Red)}";
        }

        // 2. Update Role-Specific HUD elements
        UpdateRoleHUD();
    }

    private void UpdateRoleHUD()
    {
        if (driverHUDPanel.activeSelf && playerDriver != null)
        {
            woodCarriedText.text = $"WOOD CARRIED: {playerDriver.GetCurrentWood()} / 3";
        }

        if (engineerHUDPanel.activeSelf && playerEngineer != null)
        {
            bridgeProgressText.text = "POINT AT ROOFTOP & PRESS [E] TO BUILD";
        }

        if (throwerHUDPanel.activeSelf && playerThrower != null)
        {
            supplyStatusText.text = "CLICK LEFT-MOUSE TO THROW SUPPLIES";
        }
    }
}