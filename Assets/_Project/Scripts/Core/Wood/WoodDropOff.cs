using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WoodDropOff : MonoBehaviour
{
    private EngineerCharacter engineer;

    private void Awake()
    {
        // Cache the EngineerCharacter component on this same GameObject or parent
        engineer = GetComponent<EngineerCharacter>();
        if (engineer == null)
        {
            engineer = GetComponentInParent<EngineerCharacter>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if a Driver enters the drop-off zone
        DriverCharacter driver = other.GetComponent<DriverCharacter>();
        if (driver != null && driver.GetCurrentWood() > 0)
        {
            // CRITICAL CHECK: Ensure the driver's team matches this engineer's team exactly
            if (driver.CharacterTeam == engineer.CharacterTeam)
            {
                string characterLabel = driver.IsPlayerControlled ? "PLAYER" : "NPC";

                if (engineer != null)
                {
                    int engineerSpace = engineer.GetAvailableWoodCapacity();

                    if (engineerSpace > 0)
                    {
                        int woodDelivered = driver.DeliverWood(engineerSpace);
                        engineer.AddWood(woodDelivered);

                        Debug.Log(
                            $"[{characterLabel} DRIVER - {driver.gameObject.name}] delivered {woodDelivered} wood to [{engineer.CharacterTeam}] Engineer ({engineer.gameObject.name}). " +
                            $"Driver: {driver.GetCurrentWood()}/3 | " +
                            $"Engineer: {engineer.GetCurrentWood()}/3"
                        );
                    }
                    else
                    {
                        Debug.Log($"[{characterLabel} DRIVER - {driver.gameObject.name}] [{engineer.CharacterTeam}] Engineer capacity is full!");
                    }
                }
            }
            else
            {
                // This stops Blue drivers from accidentally feeding Red engineers (and vice versa)
                Debug.Log($"[DRIVER - {driver.gameObject.name} ({driver.CharacterTeam})] Ignored drop-off: Tried to deliver to opposing [{engineer.CharacterTeam}] engineer.");
            }
        }
    }
}