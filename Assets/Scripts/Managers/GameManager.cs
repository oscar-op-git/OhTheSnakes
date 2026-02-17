using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    private int score = 0;
    public TMP_Text scoreText;
    public static bool withWalls;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;
        gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
        string playerName = PlayerPrefs.GetString("P1_NAME", "Jugador 1");
        SaveHighScore(playerName);
    }
    public void AddPoint()
    {
        score++;
        scoreText.text = "Score: " + score;
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
    public void ResetScore()
    {
        score = 0;
        scoreText.text = "Score: 0";
    }

    public void SaveHighScore(string playerName)
    {
        string key = "SCORE_" + playerName;
        int savedScore = PlayerPrefs.GetInt(key, 0);

        if (score > savedScore)
        {
            PlayerPrefs.SetInt(key, score);

            string players = PlayerPrefs.GetString("PLAYERS_LIST", "");

            if (!players.Contains(playerName + ";"))
            {
                players += playerName + ";";
                PlayerPrefs.SetString("PLAYERS_LIST", players);
            }

            PlayerPrefs.Save();
        }
    }



}
