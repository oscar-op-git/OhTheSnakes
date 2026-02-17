using UnityEngine;

public class InputManager
{
    // Teclas Jugador 1
    public static KeyCode P1_Up;
    public static KeyCode P1_Down;
    public static KeyCode P1_Left;
    public static KeyCode P1_Right;

    // Teclas Jugador 2
    public static KeyCode P2_Up;
    public static KeyCode P2_Down;
    public static KeyCode P2_Left;
    public static KeyCode P2_Right;

    /// <summary>
    /// Carga controles guardados o usa valores por defecto
    /// </summary>
    public static void LoadControls()
    {
        // Jugador 1
        P1_Up = (KeyCode)PlayerPrefs.GetInt("P1_Up", (int)KeyCode.W);
        P1_Down = (KeyCode)PlayerPrefs.GetInt("P1_Down", (int)KeyCode.S);
        P1_Left = (KeyCode)PlayerPrefs.GetInt("P1_Left", (int)KeyCode.A);
        P1_Right = (KeyCode)PlayerPrefs.GetInt("P1_Right", (int)KeyCode.D);

        // Jugador 2
        P2_Up = (KeyCode)PlayerPrefs.GetInt("P2_Up", (int)KeyCode.UpArrow);
        P2_Down = (KeyCode)PlayerPrefs.GetInt("P2_Down", (int)KeyCode.DownArrow);
        P2_Left = (KeyCode)PlayerPrefs.GetInt("P2_Left", (int)KeyCode.LeftArrow);
        P2_Right = (KeyCode)PlayerPrefs.GetInt("P2_Right", (int)KeyCode.RightArrow);
    }

    /// <summary>
    /// Guarda los controles configurados
    /// </summary>
    public static void SaveControls()
    {
        PlayerPrefs.SetInt("P1_Up", (int)P1_Up);
        PlayerPrefs.SetInt("P1_Down", (int)P1_Down);
        PlayerPrefs.SetInt("P1_Left", (int)P1_Left);
        PlayerPrefs.SetInt("P1_Right", (int)P1_Right);

        PlayerPrefs.SetInt("P2_Up", (int)P2_Up);
        PlayerPrefs.SetInt("P2_Down", (int)P2_Down);
        PlayerPrefs.SetInt("P2_Left", (int)P2_Left);
        PlayerPrefs.SetInt("P2_Right", (int)P2_Right);

        PlayerPrefs.Save();
    }
}
