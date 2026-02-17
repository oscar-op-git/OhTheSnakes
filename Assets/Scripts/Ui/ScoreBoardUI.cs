using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ScoreBoardUI : MonoBehaviour
{
    public TMP_Text scoresText;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject scorePanel;
    public void LoadScores()
    {
        scoresText.text = "";

        string players = PlayerPrefs.GetString("PLAYERS_LIST", "");
        string[] names = players.Split(';');

        Dictionary<string, int> scoreDict = new Dictionary<string, int>();

        foreach (string name in names)
        {
            if (string.IsNullOrEmpty(name)) continue;

            int score = PlayerPrefs.GetInt("SCORE_" + name, 0);
            scoreDict.Add(name, score);
        }

        // Ordenar de mayor a menor
        var ordered = scoreDict.OrderByDescending(x => x.Value);

        int rank = 1;

        foreach (var entry in ordered)
        {
            scoresText.text += rank + ". " + entry.Key + " - " + entry.Value + "\n";
            rank++;
        }
    }

    public void BackToMenu()
    {
        scorePanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

}
