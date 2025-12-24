using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 20f;
    
    // --- PŘIDÁNO ---
    public AudioClip deathSound; // Sem v Unity přetáhneš zvukový soubor
    [Range(0f, 1f)] public float volume = 1f; // Umožní ti ladit hlasitost přímo u nepřítele
    // ---------------

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // PŘEHRÁNÍ ZVUKU
        if (deathSound != null)
        {
            // Používáme PlayClipAtPoint, protože objekt 'Enemy' bude hned zničen.
            // Tato metoda vytvoří dočasný objekt, který zvuk dohraje a pak se sám smaže.
            AudioSource.PlayClipAtPoint(deathSound, transform.position, volume);
        }

        // Zničí nepřítele
        Destroy(gameObject);
    }
}