using UnityEngine;

public class HealSpawner : MonoBehaviour
{
    public GameObject healPrefab; // Tvůj prefab lékárničky
    public Transform[] spawnPoints; // Body, kde se může lékárnička objevit
    public float interval = 60f; // 60 vteřin = 1 minuta

    void Start()
    {
        // Spustí opakování funkce každých 60 vteřin
        InvokeRepeating("SpawnHeal", 5f, interval);
    }

    void SpawnHeal()
    {
        if (spawnPoints.Length == 0) return;

        // Vybere náhodný bod
        int index = Random.Range(0, spawnPoints.Length);
        
        // Vytvoří lékárničku
        Instantiate(healPrefab, spawnPoints[index].position, Quaternion.identity);
        
        Debug.Log("Lékárnička se objevila na mapě!");
    }
}