using UnityEngine;

public class LostGift : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Zkontrolujeme, zda do dárku narazil hráč
        if (other.CompareTag("Player"))
        {
            Debug.Log("Dárek nalezen!");
            LevelManager.Instance.CompleteLevel(); // Zavoláme správce levelů
            Destroy(gameObject);
        }
    }
}