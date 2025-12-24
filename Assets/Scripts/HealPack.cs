using UnityEngine;

public class HealPack : MonoBehaviour
{
    public int healAmount = 20; // Kolik HP přidá
    public AudioClip healSound;

    private void OnTriggerEnter(Collider other)
    {
        // Zkontrolujeme, zda do lékárničky narazil hráč
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                // Musíme ve skriptu PlayerHealth vytvořit metodu Heal
                playerHealth.Heal(healAmount);

                if (healSound != null)
                {
                    // Vytvoří dočasný zvukový zdroj na pozici balíčku, který se sám smaže
                    AudioSource.PlayClipAtPoint(healSound, transform.position);
                }
                
                // Lékárnička zmizí z mapy
                Destroy(gameObject);
            }
        }
    }
}