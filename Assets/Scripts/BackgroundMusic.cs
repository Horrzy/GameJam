using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    void Awake()
    {
        // Kontrola, jestli už nějaká hudba hraje
        if (instance == null)
        {
            instance = this;
            // Tento příkaz zajistí, že objekt přežije načtení nového levelu
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Pokud už hudba hraje z předchozího levelu, tento nový objekt smažeme
            Destroy(gameObject);
        }
    }
}