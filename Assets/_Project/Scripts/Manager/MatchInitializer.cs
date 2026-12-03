using UnityEngine;

public class MatchInitializer : MonoBehaviour
{
    [Header("Team Blue Spawn Points")]
    [SerializeField] private Transform blueDriverSpawn;
    [SerializeField] private Transform blueEngineerSpawn;
    [SerializeField] private Transform blueThrowerSpawn;

    [Header("Team Red Spawn Points")]
    [SerializeField] private Transform redDriverSpawn;
    [SerializeField] private Transform redEngineerSpawn;
    [SerializeField] private Transform redThrowerSpawn;

    [Header("Role Tester")]
    [SerializeField] private GameRole roleTest;

    [Header("Role Prefabs")]
    [SerializeField] private DriverCharacter driverPrefab;
    [SerializeField] private EngineerCharacter engineerPrefab;
    [SerializeField] private ThrowerCharacter throwerPrefab;

    private void Start()
    {
        GameRole playerRole = RoleManager.Instance != null
            ? RoleManager.Instance.SelectedPlayerRole
            : roleTest; // Default for testing scene directly

        SpawnTeamBlue(playerRole);
        SpawnTeamRed();
    }

    private void SpawnTeamBlue(GameRole selectedRole)
    {
        DriverCharacter d = Instantiate(driverPrefab, blueDriverSpawn.position, Quaternion.identity);
        d.Initialize(selectedRole == GameRole.Driver, Team.Blue);

        EngineerCharacter e = Instantiate(engineerPrefab, blueEngineerSpawn.position, Quaternion.identity);
        e.Initialize(selectedRole == GameRole.Engineer, Team.Blue);

        ThrowerCharacter t = Instantiate(throwerPrefab, blueThrowerSpawn.position, Quaternion.identity);
        t.Initialize(selectedRole == GameRole.Thrower, Team.Blue);
    }

    private void SpawnTeamRed()
    {
        // Team Red is controlled entirely by NPC AI
        DriverCharacter d = Instantiate(driverPrefab, redDriverSpawn.position, Quaternion.identity);
        d.Initialize(false, Team.Red);

        EngineerCharacter e = Instantiate(engineerPrefab, redEngineerSpawn.position, Quaternion.identity);
        e.Initialize(false, Team.Red);

        ThrowerCharacter t = Instantiate(throwerPrefab, redThrowerSpawn.position, Quaternion.identity);
        t.Initialize(false, Team.Red);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        // Blue team
        DrawSpawnGizmo(blueDriverSpawn, Color.blue, "Blue Driver");
        DrawSpawnGizmo(blueEngineerSpawn, Color.cyan, "Blue Engineer");
        DrawSpawnGizmo(blueThrowerSpawn, Color.magenta, "Blue Thrower");

        // Red team
        DrawSpawnGizmo(redDriverSpawn, Color.red, "Red Driver");
        DrawSpawnGizmo(redEngineerSpawn, new Color(1f, 0.5f, 0f), "Red Engineer");
        DrawSpawnGizmo(redThrowerSpawn, Color.yellow, "Red Thrower");
    }

    private void DrawSpawnGizmo(
        Transform spawn,
        Color color,
        string label)
    {
        if (spawn == null)
            return;

        Gizmos.color = color;

        // Spawn point
        Gizmos.DrawSphere(spawn.position, 0.35f);

        // Vertical marker
        Gizmos.DrawLine(
            spawn.position,
            spawn.position + Vector3.up * 1.5f
        );

        // Forward direction
        Gizmos.DrawLine(
            spawn.position,
            spawn.position + spawn.forward * 1.5f
        );

        // Wire sphere
        Gizmos.DrawWireSphere(spawn.position, 0.5f);

#if UNITY_EDITOR
        UnityEditor.Handles.color = color;
        UnityEditor.Handles.Label(
            spawn.position + Vector3.up * 1.6f,
            label
        );
#endif
    }
#endif
}