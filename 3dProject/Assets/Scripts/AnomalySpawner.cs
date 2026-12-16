using UnityEngine;

public class AnomalySpawner : MonoBehaviour
{
    [System.Serializable]
    public class ObjectVariant
    {
        public string objectName;

        [Header("Prefab Options")]
        public GameObject normalPrefab;
        public GameObject specialPrefab;

        [Header("Spawn Settings")]
        [Range(0f, 100f)]
        public float specialChance = 10f;

        public Transform spawnPoint;
    }

    [Header("Objects to Spawn")]
    public ObjectVariant[] objectsToSpawn;

    private void Start()
    {
        SpawnObjects();
    }

    private void SpawnObjects()
    {
        foreach (ObjectVariant variant in objectsToSpawn)
        {
            if (variant.normalPrefab == null || variant.specialPrefab == null)
            {
                Debug.LogWarning($"Missing prefab for {variant.objectName}");
                continue;
            }

            Transform location = variant.spawnPoint != null
                ? variant.spawnPoint
                : transform;

            bool spawnSpecial =
                Random.Range(0f, 100f) < variant.specialChance;

            GameObject prefabToSpawn = spawnSpecial
                ? variant.specialPrefab
                : variant.normalPrefab;

            GameObject spawnedObject = Instantiate(
                prefabToSpawn,
                location.position,
                location.rotation
            );

            if (spawnedObject.CompareTag("Anomaly"))
            {
                if (AnomalyCounter.Instance != null)
                {
                    AnomalyCounter.Instance.RegisterAnomaly();
                }
                else
                {
                    Debug.LogWarning("No AnomalyCounter exists in the scene.");
                }
            }
        }
    }
}
