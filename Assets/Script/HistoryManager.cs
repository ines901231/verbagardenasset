using UnityEngine;
using TMPro;

public class HistoryManager : MonoBehaviour
{
    public GameObject historyPanel;
    public TextMeshProUGUI historyText;
    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        historyPanel.SetActive(false);
    }

    public void ShowHistory()
    {
        historyPanel.SetActive(true);
        pauseButton.SetActive(false);
        joystick.SetActive(false);
        wordBankButton.SetActive(false);

        string data = PlayerPrefs.GetString("history", "");
        string[] entries = data.Split('#');
        Debug.Log("DATA HISTORY: " + data);

        historyText.text = "";

        foreach (string entry in entries)
        {
            if (string.IsNullOrEmpty(entry))
                continue;

            string[] parts = entry.Split('|');

            if (parts.Length == 5)
            {
                string tema = parts[0];
                string mode = parts[1];
                string skor = parts[2];
                string waktu = parts[3];
                string tanggal = parts[4];

                string modeText = mode == "CH" ? "Challenge" : "Trial";

                historyText.text +=
                    "Tema: " + tema + "\n" +
                    "Mode: " + modeText + "\n" +
                    "Skor: " + skor + "\n" +
                    "Waktu: " + waktu + "\n" +
                    "Tanggal: " + tanggal + "\n\n";
            }
        }
    }

    public void CloseHistory()
    {
        historyPanel.SetActive(false);
        pauseButton.SetActive(true);
        joystick.SetActive(true);
        wordBankButton.SetActive(true);
    }
}

