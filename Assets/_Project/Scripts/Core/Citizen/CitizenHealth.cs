using UnityEngine;
using System;
using Unity.VisualScripting;

[RequireComponent(typeof(Collider2D))]
public class CitizenHealth : MonoBehaviour
{
    [Header("Team Alignment")]
    [SerializeField] private Team assignedTeam = Team.Blue;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 100f;
    [SerializeField] private float healthDrainRate = 2f; // HP lost per second

    [Header("Citizen")]
    [SerializeField] public Citizen[] citizensOnRooftop;

    private float currentHealth;
    private bool isLost = false;

    private void Start()
    {
        currentHealth = startingHealth;
    }

    private void Update()
    {
        if (isLost) return;

        // Health gradually decreases over time
        currentHealth -= healthDrainRate * Time.deltaTime;
        // Debug.Log($"Citizen at {gameObject.name} health depleteng:{currentHealth}!");

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            isLost = true;

            foreach (Citizen citizen in citizensOnRooftop)
            {
                if (citizen != null)
                {
                    Destroy(citizen.gameObject);
                    MatchTracker.Instance?.TrackCitizenLost(assignedTeam); // <--- ADD THIS
                    Debug.Log($"Citizen on team {assignedTeam} at {gameObject.name} was LOST!");
                }
            }

            //PWEDE RIN NAMANG GRADUALLY IDESTROY
            Array.Clear(citizensOnRooftop, 0, citizensOnRooftop.Length);
            Debug.Log($"Citizen at {gameObject.name} was LOST!");
        }
    }

    public void ReceiveSupplies(float amount)
    {
        if (isLost) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        // Debug.Log($"Citizen healed! Current HP: {currentHealth:F0}/{maxHealth}");
    }

    public Team GetTeam() => assignedTeam;
    public float GetCurrentHealth() => currentHealth;
    public float GetHealthPercentage() => (currentHealth / maxHealth) * 100f;
    public bool IsLost() => isLost;
}