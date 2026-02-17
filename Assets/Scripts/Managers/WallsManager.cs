using UnityEngine;

public class WallsManager : MonoBehaviour
{
    void Start()
    {
        int mode = PlayerPrefs.GetInt("GAME_MODE", 0);

        if (mode == (int)GameMode.NoWalls)
        {
            gameObject.SetActive(false);
        }
    }
}
