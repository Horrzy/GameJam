using UnityEngine;

public class GiftSpawner : MonoBehaviour
{
    public GameObject giftPrefab;    // Tvůj prefab dárku
    public Transform[] spawnPoints; // Místa, kde se dárek může objevit

    void Start()
    {
        SpawnGift();
    }

    void SpawnGift()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("Nejsou nastaveny žádné body pro spawn dárku!");
            return;
        }

        // Vybere náhodný index ze seznamu bodů
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Vytvoří dárek na vybraném místě
        Instantiate(giftPrefab, selectedPoint.position, giftPrefab.transform.rotation);
        
        Debug.Log("Dárek byl náhodně vytvořen na pozici: " + selectedPoint.name);
    }
}