using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public Camera mainCamera;
    public Transform snowglobeTarget; 
    public float zoomSpeed = 2f;
    public CanvasGroup menuUI; 
    public Image fadeOverlay; 

    public GameObject rulesPanel;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioListener.pause = true;
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        AudioListener.pause = false;
        StartCoroutine(TransitionToGame());
    }

    IEnumerator TransitionToGame()
    {
        // 1. Schováme tlačítka
        float timer = 0;
        if (menuUI != null)
        {
            while (timer < 1f)
            {
                timer += Time.deltaTime;
                menuUI.alpha = 1 - timer;
                yield return null;
            }
        }

        // 2. Přiblížení kamery
        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;
        
        float progress = 0;
        while (progress < 1f)
        {
            progress += Time.deltaTime * zoomSpeed;
            mainCamera.transform.position = Vector3.Lerp(startPos, snowglobeTarget.position, progress);
            mainCamera.transform.rotation = Quaternion.Lerp(startRot, snowglobeTarget.rotation, progress);
            yield return null;
        }

        // 3. Ztmívačka
        timer = 0;
        if (fadeOverlay != null)
        {
            while (timer < 1f)
            {
                timer += Time.deltaTime;
                fadeOverlay.color = new Color(0, 0, 0, timer);
                yield return null;
            }
        }

        // 4. Načtení scény
        SceneManager.LoadScene("Level"); 
    } // <--- TADY končí animace

    // --- TYTO METODY MUSÍ BÝT SAMOSTATNĚ TADY ---

    public void OpenRules()
    {
        rulesPanel.SetActive(true); // Ukáže pravidla
    }

    public void CloseRules()
    {
        rulesPanel.SetActive(false); // Schová pravidla
    }

    public void QuitGame() // Přidal jsem ti i funkci pro ukončení hry, kdybys chtěl
    {
        Application.Quit();
        Debug.Log("Hra se ukončila");
    }
}