using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class SupplyProjectile : MonoBehaviour
{
    [Header("Team Alignment")]
    [SerializeField] private Team assignedTeam = Team.Blue;

    [SerializeField] private float speed = 8f;
    [SerializeField] private float healAmount = 25f;
    [SerializeField] private float lifetime = 3f;

    private Vector2 moveDirection;

    public void Launch(Vector2 direction, Team throwerTeam)
    {
        moveDirection = direction.normalized;

        // Assign the projectile to the same team as the thrower.
        assignedTeam = throwerTeam;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CitizenHealth citizen = other.GetComponent<CitizenHealth>();
        if (citizen != null && !citizen.IsLost())
        {
            citizen.ReceiveSupplies(healAmount);
            MatchTracker.Instance?.TrackSupplyDelivered(assignedTeam);
            Destroy(gameObject); // Consume supply package
        }
    }
}