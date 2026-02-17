using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Controla el panel de ajustes del juego
/// </summary>
public class SettingsUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;
    public GameObject mainMenuPanel;

    [Header("Player Mode")]
    public TMP_Dropdown playerModeDropdown;

    [Header("P1 Key Bindings")]
    public Button upButton;
    public Button downButton;
    public Button leftButton;
    public Button rightButton;

    private bool waitingForKey = false;
    private P1Action currentAction;
    [Header("Player Panels")]
    public GameObject player1Panel;
    public GameObject player2Panel;

    public TMP_InputField player1NameInput;
    public TMP_InputField player2NameInput;


    public TMP_Text upText;
    public TMP_Text downText;
    public TMP_Text leftText;
    public TMP_Text rightText;

    void Start()
    {
        // Cargar valor guardado
        int savedMode = PlayerPrefs.GetInt("PLAYER_MODE", 0);
        // Evitar que dispare el evento al setear valor
        playerModeDropdown.SetValueWithoutNotify(savedMode);

        player1NameInput.text = PlayerPrefs.GetString("P1_NAME", "Jugador 1");
        player2NameInput.text = PlayerPrefs.GetString("P2_NAME", "Jugador 2");

        UpdatePlayerPanels(savedMode);


    }

    void Update()
    {
        if (!waitingForKey) return;

        if (Input.anyKeyDown)
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    SaveKey(currentAction, key);
                    waitingForKey = false;
                    break;
                }
            }
        }
    }


    public void OnPlayerModeChanged(int value)
    {
        Debug.Log("Opciones en dropdown = " + playerModeDropdown.options.Count);
        Debug.Log("Valor recibido = " + value);

        PlayerPrefs.SetInt("PLAYER_MODE", value);
        UpdatePlayerPanels(value);
    }

    public void StartRebinding(int actionIndex)
    {
        waitingForKey = true;
        currentAction = (P1Action)actionIndex;
        Debug.Log("Esperando tecla para: " + currentAction);
    }

    void UpdatePlayerPanels(int value)
    {
        Debug.Log("Dropdown value recibido = " + value);
        player2Panel.SetActive(value == 1);
    }

    public void BackToMenu()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SaveNames()
    {
        if (player1NameInput == null || player2NameInput == null)
            return;
        PlayerPrefs.SetString("P1_NAME", player1NameInput.text);
        PlayerPrefs.SetString("P2_NAME", player2NameInput.text);
        PlayerPrefs.Save();
    }

    void SaveKey(P1Action action, KeyCode key)
    {
        PlayerPrefs.SetString("P1_" + action.ToString(), key.ToString());
        PlayerPrefs.Save();

        switch (action)
        {
            case P1Action.Up:
                upText.text = key.ToString();
                break;
            case P1Action.Down:
                downText.text = key.ToString();
                break;
            case P1Action.Left:
                leftText.text = key.ToString();
                break;
            case P1Action.Right:
                rightText.text = key.ToString();
                break;
        }
    }


}
