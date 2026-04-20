using UnityEngine;
using TMPro;

public class IntroPopupSimple : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI textUI;
    public string[] lines;

    int index = 0;

    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;

    void Start()
    {
        if (PlayerPrefs.GetInt("intro_done", 0) == 1)
        {
            panel.SetActive(false);

            pauseButton.SetActive(true);
            joystick.SetActive(true);
            wordBankButton.SetActive(true);

            return;
        }

        panel.SetActive(true);
        textUI.text = lines[index];
        pauseButton.SetActive(false);
        joystick.SetActive(false);
        wordBankButton.SetActive(false);
    }

    public void Next()
    {
        index++;

        if (index < lines.Length)
        {
            textUI.text = lines[index];
        }
        else
        {
            panel.SetActive(false);

            pauseButton.SetActive(true);
            joystick.SetActive(true);
            wordBankButton.SetActive(true);

            PlayerPrefs.SetInt("intro_done", 1);
            PlayerPrefs.Save();
        }
    }
}