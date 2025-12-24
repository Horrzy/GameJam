using UnityEngine;

public class Snowball : MonoBehaviour
{
    public float damage = 10f;

    void OnCollisionEnter(Collision collision)
    {
        // Podíváme se, jestli jsme trefili něco se skriptem Enemy
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        // Koule se při nárazu do čehokoli rozbije (zmizí)
        Destroy(gameObject);
    }
}