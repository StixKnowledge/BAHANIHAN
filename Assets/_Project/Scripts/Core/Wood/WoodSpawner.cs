using UnityEngine;

public class WoodSpawner : MonoBehaviour
{
    [SerializeField] private GameObject woodPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxActiveWood = 5;
    [SerializeField] private Transform[] spawnLocations;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawnWood();
        }
    }

    private void TrySpawnWood()
    {
        int currentCount = FindObjectsByType<Wood>(FindObjectsSortMode.None).Length;
        if (currentCount < maxActiveWood)
        {
            Transform randomSpawnLocation = spawnLocations[Random.Range(0, spawnLocations.Length)];

            Instantiate(woodPrefab, randomSpawnLocation.position, Quaternion.identity);
        }
    }

    private void OnDrawGizmos()
    {
        if (spawnLocations == null)
            return;

        Gizmos.color = Color.green;

        foreach (Transform spawnLocation in spawnLocations)
        {
            if (spawnLocation == null)
                continue;

            Gizmos.DrawSphere(spawnLocation.position, 0.3f);
        }
    }
}