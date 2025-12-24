using UnityEngine;
using TMPro; // Nutné pro TextMeshPro

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public TextMeshProUGUI hpText; // Sem přetáhneš ten nový text

    void Start()
    {
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0) health = 0;

        UpdateUI();

        if (health <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        health += amount;
        
        // Nepřelezeme maximální zdraví (např. 100)
        if (health > 100) health = 100;

        UpdateUI(); // Aktualizujeme text/barvu v rohu
        Debug.Log("Hráč se vyléčil. Aktuální HP: " + health);
    }

    // Tahle funkce se postará o to, aby text odpovídal realitě
    void UpdateUI()
    {
        if (hpText != null)
        {
            hpText.text = health + "/100";

            // Logika pro změnu barvy podle zdraví
        if (health > 70)
        {
            hpText.color = Color.green; // Hodně životů - bílá
        }
        else if (health > 30)
        {
            hpText.color = Color.yellow; // Středně - žlutá
        }
        else
        {
            hpText.color = Color.red; // Málo - červená
        }
        }
    }

    void Die()
    {
        Debug.Log("Hráč zemřel!");
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}