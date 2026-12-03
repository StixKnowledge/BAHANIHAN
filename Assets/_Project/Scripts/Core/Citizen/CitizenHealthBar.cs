using UnityEngine;
using UnityEngine.UI;

public class CitizenHealthBar : MonoBehaviour
{
    [SerializeField] private CitizenHealth citizenHealth;
    [SerializeField] private Citizen citizen;

    [SerializeField] private Image fillImage;
    [SerializeField] private Slider healthSlider;

    [Header("Health State Colors")]
    [SerializeField] private Color safeColor = Color.green;        // 75-100%
    [SerializeField] private Color concernedColor = Color.yellow;   // 50-74%
    [SerializeField] private Color criticalColor = new Color(1f, 0.5f, 0f); // 25-49%
    [SerializeField] private Color emergencyColor = Color.red;     // 1-24%

    private void OnEnable()
    {
        if (citizen != null)
        {
            citizen.OnStartedEvacuating += HideHealthBar;
        }
    }

    private void OnDisable()
    {
        if (citizen != null)
        {
            citizen.OnStartedEvacuating -= HideHealthBar;
        }
    }
    private void Update()
    {
        if (citizenHealth == null || citizen == null) return;

        if (citizenHealth.IsLost())
        {
            HideHealthBar();
            return;
        }

        if (citizen != null && citizen.IsRescued())
        {
            HideHealthBar();
            return;
        }

        float hpPct = citizenHealth.GetHealthPercentage();
        healthSlider.value = hpPct / 100f;

        // Update health bar color based on GDD thresholds
        if (hpPct >= 75f) fillImage.color = safeColor;
        else if (hpPct >= 50f) fillImage.color = concernedColor;
        else if (hpPct >= 25f) fillImage.color = criticalColor;
        else fillImage.color = emergencyColor;
    }
    private void HideHealthBar()
    {
        gameObject.SetActive(false);
    }
}