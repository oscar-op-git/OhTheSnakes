using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class MainMenuUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject panelMainMenu;
    public GameObject panelGameMode;
    [SerializeField] private GameObject playButton;

    // Cargar la escena del juego


    void Start()
    {
        ShowMainMenu();
        // Selecciona automáticamente el botón Jugar
        EventSystem.current.SetSelectedGameObject(null);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
        panelMainMenu.SetActive(true);
        panelGameMode.SetActive(false);
    }

    // Abrir menú de ajustes
    public void OpenSettings()
    {
        // Aquí luego activaremos el panel de ajustes
        Debug.Log("Abrir ajustes");
        settingsPanel.SetActive(true);
    }

    /// Cierra el panel de ajustes
    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }

    // Abrir puntuaciones
    public void OpenScoreboard()
    {
        Debug.Log("Abrir puntuaciones");
    }

    // Salir del juego
    public void QuitGame()
    {
        Application.Quit();
    }

    // --- BOTÓN JUGAR ---
    public void OnPlayPressed()
    {
        panelMainMenu.SetActive(false);
        panelGameMode.SetActive(true);
    }

    // --- BOTÓN VOLVER ---
    public void OnBackFromGameMode()
    {
        panelGameMode.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void ShowMainMenu()
    {
        HideAll();
        panelMainMenu.SetActive(true);
 
    }

    void HideAll()
    {
        panelMainMenu.SetActive(false);
        panelGameMode.SetActive(false);
        settingsPanel.SetActive(false);
    }

    
}
