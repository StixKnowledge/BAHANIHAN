using UnityEngine;
using System;

public enum FloodStage
{
    Normal,         // 10:00 - 7:00
    RisingWater,    // 07:00 - 4:00
    CriticalFlood,  // 04:00 - 2:00
    Emergency       // 02:00 - 0:00
}

public class MatchTimer : MonoBehaviour
{
    public static MatchTimer Instance { get; private set; }

    [Header("Timer Settings")]
    [SerializeField] private float matchDurationInSeconds = 600f; // 10 minutes default

    private float timeRemaining;
    private bool isTimerRunning = false;
    private FloodStage currentStage = FloodStage.Normal;

    public event Action<FloodStage> OnFloodStageChanged;
    public event Action OnMatchEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        timeRemaining = matchDurationInSeconds;
        isTimerRunning = true;
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isTimerRunning = false;
            OnMatchEnded?.Invoke();
            Debug.Log("Match Timer Ended! Triggering Final Evacuation Results...");
        }

        CheckFloodStage();
    }

    private void CheckFloodStage()
    {
        FloodStage newStage = currentStage;

        if (timeRemaining > 420f) newStage = FloodStage.Normal;          // > 7 mins
        else if (timeRemaining > 240f) newStage = FloodStage.RisingWater;   // 4 - 7 mins
        else if (timeRemaining > 120f) newStage = FloodStage.CriticalFlood; // 2 - 4 mins
        else newStage = FloodStage.Emergency;                               // < 2 mins

        if (newStage != currentStage)
        {
            currentStage = newStage;
            OnFloodStageChanged?.Invoke(currentStage);
            Debug.Log($"Flood Stage Advanced to: {currentStage}");
        }
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public FloodStage GetCurrentStage() => currentStage;
    public float GetTimeRemaining() => timeRemaining;
}