using UnityEngine;

public class SnowmanSpawner : MonoBehaviour
{
    public GameObject snowmanPrefab; // Sem v Inspectoru přetáhneš ten Prefab
    public float spawnInterval = 3f; // Každé 3 vteřiny se objeví nový
    public Transform[] spawnPoints; // Seznam míst, kde se můžou objevit

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnSnowman();
            timer = 0;
        }
    }

    void SpawnSnowman()
    {
        if (spawnPoints.Length == 0) return;

        // Vybere náhodné místo ze seznamu spawnPoints
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Vytvoří sněhuláka na daném místě
        Instantiate(snowmanPrefab, selectedPoint.position, selectedPoint.rotation);
    }
}