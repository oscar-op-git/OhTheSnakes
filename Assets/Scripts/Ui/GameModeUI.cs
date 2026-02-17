using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeUI : MonoBehaviour
{
    public void SelectWalls()
    {
        PlayerPrefs.SetInt("GAME_MODE", (int)GameMode.Walls);
        SceneManager.LoadScene("Game");
    }

    public void SelectNoWalls()
    {
        PlayerPrefs.SetInt("GAME_MODE", (int)GameMode.NoWalls);
        SceneManager.LoadScene("Game");
    }
}
