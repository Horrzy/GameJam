using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance; // Singleton pro snadný přístup

    void Awake()
    {
        // Zajistíme, aby byl ve hře jen jeden LevelManager
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CompleteLevel()
    {
        // Zjistíme index aktuální scény a přičteme 1
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Pokud existuje další scéna v pořadí, načteme ji
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("Gratuluji! Vyhrál jsi celou hru!");
            // Tady můžeš načíst scénu s titulky nebo menu
            SceneManager.LoadScene(0); 
        }
    }
}