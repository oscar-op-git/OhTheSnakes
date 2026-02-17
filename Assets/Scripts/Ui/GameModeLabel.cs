using TMPro;
using UnityEngine;

public class GameModeLabel : MonoBehaviour
{
    [SerializeField] TMP_Text modeText;

    void Start()
    {
        int mode = PlayerPrefs.GetInt("GAME_MODE", 0);

        if (mode == (int)GameMode.Walls)
            modeText.text = "Modo: Con Muros";
        else
            modeText.text = "Modo: Sin Muros";
    }
}
