using TMPro;
using UnityEngine;

public class ScoreboardManager : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI text;

    public void ShowScoreboard()
    {
        panel.SetActive(true);

        string history = PlayerPrefs.GetString("finalHistory", "");
        string[] entries = history.Split('#');

        text.text = "";

        foreach (string entry in entries)
        {
            if (string.IsNullOrEmpty(entry)) continue;

            string[] parts = entry.Split('|');

            string score = parts[1];
            string time = parts[2];

            text.text += "Skor: " + score + "\n" + time + "\n\n";
        }
    }

    public void ClosePanel()
    {
        panel.SetActive(false);
    }
}