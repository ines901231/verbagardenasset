using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGameManager : MonoBehaviour
{
    public GameObject confirmPanel;
    public GameObject resultPanel;

    public TextMeshProUGUI totalWordText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI detailText;

    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;

    public void OnInteractFinish()
    {
        confirmPanel.SetActive(true);
    }

    public void OnConfirmYes()
    {
        confirmPanel.SetActive(false);
        ShowResult();
    }

    public void OnConfirmNo()
    {
        confirmPanel.SetActive(false);
    }
    void ShowResult()
    {
        string[] themes = { "Sekolah", "Tubuh", "Makanan", "Harga" };

        int totalWords = 0;
        string detail = "";

        foreach (string theme in themes)
        {
            string key = "wordBank_" + theme;
            string data = PlayerPrefs.GetString(key, "");

            int count = 0;

            if (!string.IsNullOrEmpty(data))
            {
                string[] entries = data.Split('|');
                count = entries.Length - 1;
            }

            totalWords += count;

            detail += theme + ": " + count + " / 25\n";
        }

        string history = PlayerPrefs.GetString("history", "");
        string[] entriesHistory = history.Split('#');

        Dictionary<string, int> bestTrial = new Dictionary<string, int>();
        Dictionary<string, int> firstChallenge = new Dictionary<string, int>();

        foreach (string entry in entriesHistory)
        {
            if (string.IsNullOrEmpty(entry)) continue;

            string[] parts = entry.Split('|');

            string tema = parts[0];
            string mode = parts[1];
            string skor = parts[2];

            int correct = int.Parse(skor.Split('/')[0]);

            if (mode == "CH")
            {
                if (!firstChallenge.ContainsKey(tema))
                {
                    firstChallenge[tema] = correct;
                }
            }
            if (mode == "TR")
            {
                if (!bestTrial.ContainsKey(tema) || correct > bestTrial[tema])
                {
                    bestTrial[tema] = correct;
                }
            }
        }

        int totalScore = 0;

        string[] themesScore = { "Sekolah", "Tubuh", "Makanan", "Harga" };

        foreach (string tema in themesScore)
        {
            int trialScore = bestTrial.ContainsKey(tema) ? bestTrial[tema] : 0;
            int challengeScore = firstChallenge.ContainsKey(tema) ? firstChallenge[tema] : 0;

            totalScore += trialScore + challengeScore;
        }

        totalWordText.text = "Total Kata: " + totalWords + " / 100";
        scoreText.text = "Skor: " + totalScore + " / 100";

        detailText.text = detail;

        resultPanel.SetActive(true);

        SaveFinalResult(totalWords, totalScore, detail);
    }

    public void CloseResult()
    {
        resultPanel.SetActive(false);
        ResetGameData();
        SceneManager.LoadScene("StartMenu");
    }

    void SaveFinalResult(int totalWords, int totalScore, string detail)
    {
        string history = PlayerPrefs.GetString("finalHistory", "");

        string newEntry =
            "FINISH|" +
            totalScore + "/100|" +
            System.DateTime.Now.ToString("dd/MM HH:mm") + "|" +
            detail.Replace("\n", ",") + "#";

        history += newEntry;

        PlayerPrefs.SetString("finalHistory", history);
        PlayerPrefs.Save();
    }

    public void ResetGameData()
    {
        PlayerPrefs.DeleteKey("history");

        PlayerPrefs.DeleteKey("wordBank_Sekolah");
        PlayerPrefs.DeleteKey("wordBank_Tubuh");
        PlayerPrefs.DeleteKey("wordBank_Makanan");
        PlayerPrefs.DeleteKey("wordBank_Harga");

        PlayerPrefs.DeleteKey("npc3_interacted");

        PlayerPrefs.Save();

        Debug.Log("Game data reset, scoreboard aman");
    }
}