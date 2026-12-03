using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Wood : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Driver"))
        {
            DriverCharacter driver = other.GetComponent<DriverCharacter>();

            if (driver != null && driver.TryCollectWood())
            {
                Debug.Log("Collecting Wood");
                Destroy(gameObject);
            }
        }
    }
}