using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject snowballPrefab; // Sem dáš ten Prefab z okna Project
    public Transform muzzlePoint;     // Sem dáš ten prázdný objekt Muzzle
    public float shotForce = 20f;     // Síla výstřelu
    public float fireRate = 0.5f;     // Mezera mezi výstřely

    public AudioSource audioSource;
    public AudioClip shootSound;

    private float nextTimeToFire = 0f;

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        // 1. Vytvoříme kouli na pozici Muzzle
        GameObject snowball = Instantiate(snowballPrefab, muzzlePoint.position, muzzlePoint.rotation);

        // 2. Získáme její Rigidbody a udělíme jí sílu směrem vpřed
        Rigidbody rb = snowball.GetComponent<Rigidbody>();
        rb.AddForce(muzzlePoint.forward * shotForce, ForceMode.Impulse);

        // --- PŘEHRÁNÍ ZVUKU ---
        if (audioSource != null && shootSound != null)
        {
            // PlayOneShot je nejlepší – zvuky se můžou překrývat, 
            // když střílíš rychle za sebou
            audioSource.PlayOneShot(shootSound);
        }

        // 3. Po 3 vteřinách kouli smažeme, aby nezatěžovala hru
        Destroy(snowball, 3f);
    }
}