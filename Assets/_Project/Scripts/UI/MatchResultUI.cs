using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MatchResultsUI : MonoBehaviour
{
    [Header("UI Panel")]
    [SerializeField] private GameObject resultsPanel;

    [Header("Winner / Header Text")]
    [SerializeField] private TMP_Text winnerText;

    [Header("Blue Team Stat Texts")]
    [SerializeField] private TMP_Text blueRescuedText;
    [SerializeField] private TMP_Text blueLostText;
    [SerializeField] private TMP_Text blueSuppliesText;
    [SerializeField] private TMP_Text blueBridgesText;
    [SerializeField] private TMP_Text blueScoreText;

    [Header("Red Team Stat Texts")]
    [SerializeField] private TMP_Text redRescuedText;
    [SerializeField] private TMP_Text redLostText;
    [SerializeField] private TMP_Text redSuppliesText;
    [SerializeField] private TMP_Text redBridgesText;
    [SerializeField] private TMP_Text redScoreText;

    private void Start()
    {
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(false);
        }

        if (MatchTimer.Instance != null)
        {
            MatchTimer.Instance.OnMatchEnded += DisplayResults;
        }
    }

    private void OnDestroy()
    {
        if (MatchTimer.Instance != null)
        {
            MatchTimer.Instance.OnMatchEnded -= DisplayResults;
        }
    }

    public void DisplayResults()
    {
        Time.timeScale = 0f; // Pause gameplay execution
        resultsPanel.SetActive(true);

        MatchTracker tracker = MatchTracker.Instance;
        if (tracker != null)
        {
            // 1. Calculate Scores
            int blueScore = tracker.GetTeamScore(Team.Blue);
            int redScore = tracker.GetTeamScore(Team.Red);

            // 2. Populate Blue Team Stats
            blueRescuedText.text = $"Rescued:  {tracker.BlueRescued}";
            blueLostText.text = $"Lost:     {tracker.BlueLost}";
            blueSuppliesText.text = $"Supplies: {tracker.BlueSuppliesDelivered}";
            blueBridgesText.text = $"Bridges:  {tracker.BlueBridgesBuilt}";
            blueScoreText.text = $"SCORE:    {blueScore}";

            // 3. Populate Red Team Stats
            redRescuedText.text = $"Rescued:  {tracker.RedRescued}";
            redLostText.text = $"Lost:     {tracker.RedLost}";
            redSuppliesText.text = $"Supplies: {tracker.RedSuppliesDelivered}";
            redBridgesText.text = $"Bridges:  {tracker.RedBridgesBuilt}";
            redScoreText.text = $"SCORE:    {redScore}";

            // 4. Determine and Display Winner
            if (blueScore > redScore)
            {
                winnerText.text = "BLUE TEAM WINS!";
                winnerText.color = Color.cyan;
            }
            else if (redScore > blueScore)
            {
                winnerText.text = "RED TEAM WINS!";
                winnerText.color = Color.red;
            }
            else
            {
                winnerText.text = "IT'S A DRAW!";
                winnerText.color = Color.yellow;
            }
        }
    }

    public void RestartMatch()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("RoleSelectionScene");
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}