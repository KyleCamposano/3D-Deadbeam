
using UnityEngine;
using TMPro;

[System.Serializable]
public class SpawnZone
{
    public string zoneName;
    public Transform[] spawnPoints;
}

public class GeneratorManager : MonoBehaviour
{
    public int generatorsActivated = 0;
    public TextMeshProUGUI generatorText;
    public EnemySpawner enemySpawner;

    [Header("Spawning")]
    public GameObject generatorPrefab;
    public SpawnZone[] zones; // one generator spawns per zone
    public float spawnHeightOffset = 1f; // lifts generator to sit on the floor

    private int generatorsToSpawn;

    private void Start()
    {
        SpawnGenerators();
        UpdateUI();
    }

    private void SpawnGenerators()
    {
        if (generatorPrefab == null || zones.Length == 0)
        {
            Debug.LogWarning("GeneratorManager: missing generator prefab or spawn points");
            return;
        }

        generatorsToSpawn = 0;

        foreach (SpawnZone zone in zones)
        {
            if (zone.spawnPoints.Length == 0)
            {
                continue;
            }

            // pick random spot in this zone
            Transform point = zone.spawnPoints[Random.Range(0, zone.spawnPoints.Length)];
            Instantiate(generatorPrefab, point.position + Vector3.up * spawnHeightOffset, point.rotation);
            generatorsToSpawn++;
        }
    }

    public int GetTotalGenerators()
    {
        return generatorsToSpawn;
    }

    public void GeneratorActivated()
    {
        generatorsActivated++;
        UpdateUI();

        if (enemySpawner != null)
        {
            enemySpawner.SpawnEnemies();
        }

        Debug.Log("Generators: " + generatorsActivated + " / " + generatorsToSpawn);
    }

    private void UpdateUI()
    {
        if (generatorText != null)
        {
            generatorText.text = "Generators: " + generatorsActivated + " / " + generatorsToSpawn;
        }
    }
}
