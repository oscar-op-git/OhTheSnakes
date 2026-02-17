using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public Color wallsModeColor = new Color(0.1f, 0.1f, 0.1f);
    public Color noWallsModeColor = new Color(0.15f, 0.2f, 0.3f);

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        GameMode mode = (GameMode)PlayerPrefs.GetInt("GAME_MODE", 0);

        if (mode == GameMode.Walls)
            sr.color = wallsModeColor;
        else
            sr.color = noWallsModeColor;
    }
}
