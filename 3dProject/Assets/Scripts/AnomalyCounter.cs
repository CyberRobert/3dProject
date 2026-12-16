using UnityEngine;

public class AnomalyCounter : MonoBehaviour
{
    public static AnomalyCounter Instance { get; private set; }

    public int AnomalyCount { get; private set; }

    private void Awake()
    {
        AnomalyCount = 0;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterAnomaly()
    {
        AnomalyCount++;

        Debug.Log("Anomaly spawned. Current count: " + AnomalyCount);
    }

    public void ResetCount()
    {
        AnomalyCount = 0;
    }
}
