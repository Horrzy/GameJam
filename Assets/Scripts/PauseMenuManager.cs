using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    // --- VŠECHNY PROMĚNNÉ MUSÍ BÝT TADY UVNITŘ ---
    public static bool isPaused = false;

    public GameObject pauseMenuUI;    // Panel hlavního pauze menu
    public GameObject settingsPanel;  // Panel s nastavením (slidery)

    public Slider volumeSlider;
    public Slider sensitivitySlider;

    public MouseLook mouseLookScript; // Referenční políčko pro citlivost

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        settingsPanel.SetActive(false); // Pojistka: schová i nastavení, pokud bylo otevřené
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Hra se zastaví!
        isPaused = true;
        Cursor.lockState = CursorLockMode.None; // Uvolní myš pro klikání
        Cursor.visible = true; // Pojistka: myš musí být vidět
    }

        // Tato funkce se zavolá po kliknutí na tlačítko Settings
    public void OpenSettings()
    {
        Debug.Log("Tlacitko Settings bylo zmacknuto!");
        if (settingsPanel == null) {
            Debug.LogError("CHYBA: settingsPanel neni prirazen v Inspectoru!");
            return;
        }
        
        pauseMenuUI.SetActive(false);
        settingsPanel.SetActive(true);
        Debug.Log("Panel " + settingsPanel.name + " by mel byt ted aktivni: " + settingsPanel.activeSelf);
    }

    // Tato funkce se zavolá po kliknutí na tlačítko Zpět (Back) v nastavení
    public void CloseSettings()
    {
        settingsPanel.SetActive(false); // Schová nastavení
        pauseMenuUI.SetActive(true);    // Znovu ukáže hlavní menu
    }

    public void LeaveGame()
    {
        Time.timeScale = 1f; // Vždy vrátit čas před odchodem!
        SceneManager.LoadScene(0); // Načte hlavní menu (index 0 v Build Settings)
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        Debug.Log("Nastavuji hlasitost na: " + volume);
    }

    public void SetSensitivity(float sens)
    {
        if (mouseLookScript != null)
        {
            mouseLookScript.mouseSensitivity = sens;
            Debug.Log("Nová citlivost: " + mouseLookScript.mouseSensitivity);
        }
    }
}