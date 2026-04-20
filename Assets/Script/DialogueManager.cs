using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public GameObject challengePanel;
    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;

    public Image npcPortrait;
    public GameObject nextButton;
    public TextMeshProUGUI nextButtonText;

    public GameObject choicePanel;

    public TypingChallenge typingChallenge;

    public NPC3Manager npc3Manager;
    private bool isNPC3 = false;
    public string[] currentLines;

    private int index;

    void Start()
    {
        dialoguePanel.SetActive(false);
        challengePanel.SetActive(false);
        choicePanel.SetActive(false);
    }

    public void SetNPC3Manager(NPC3Manager manager)
    {
        npc3Manager = manager;
        isNPC3 = true;
    }

    public void SetTypingChallenge(TypingChallenge tc)
    {
        typingChallenge = tc;
        isNPC3 = false;
    }

    public void StartDialogue(Sprite portrait)
    {
        npcPortrait.sprite = portrait;

        pauseButton.SetActive(false);
        joystick.SetActive(false);
        wordBankButton.SetActive(false);

        Debug.Log("StartDialogue jalan, TC: " + typingChallenge);
        if (!isNPC3 && typingChallenge == null)
        {
            Debug.LogError("TypingChallenge belum diset!");
            return;
        }

        index = 0;

        dialoguePanel.SetActive(true);
        nextButton.SetActive(true);

        var button = nextButton.GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(NextLine);

        if (isNPC3)
        {
            if (currentLines != null && currentLines.Length > 0)
            {
                dialogueText.text = currentLines[index];
            }
        }
        else
        {
            if (!typingChallenge.IsTrialCompleted())
            {
                dialogueText.text = typingChallenge.introLines[index];
            }
            else
            {
                dialogueText.text = typingChallenge.repeatLines[index];
            }
        }

        nextButtonText.text = "";
    }

    public void ShowChoice()
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = "Itu terdengar seperti sebuah tantangan bagiku.";

        nextButton.SetActive(false);
        choicePanel.SetActive(true);
    }

    public void OnChooseTrial()
    {
        choicePanel.SetActive(false);
        dialoguePanel.SetActive(false);

        if (isNPC3)
        {
            npc3Manager.StartTrial();
        }
        else
        {
            typingChallenge.StartTrial();
        }
    }

    public void OnChooseChallenge()
    {
        choicePanel.SetActive(false);
        dialoguePanel.SetActive(false);

        if (isNPC3)
        {
            npc3Manager.StartChallengeMode();
        }
        else
        {
            typingChallenge.StartChallengeMode();
        }
    }

    public void NextLine()
    {
        if (isNPC3)
        {
            index++;

            if (currentLines != null && index < currentLines.Length)
            {
                dialogueText.text = currentLines[index];
            }
            else
            {
                dialoguePanel.SetActive(false);

                if (!npc3Manager.hasInteracted)
                {
                    npc3Manager.hasInteracted = true;

                    PlayerPrefs.SetInt("npc3_interacted", 1);
                    PlayerPrefs.Save();

                    npc3Manager.StartTrial();
                }
                else
                {
                    ShowChoice();
                }
            }

            return;
        }
        index++;

        if (!typingChallenge.IsTrialCompleted())
        {
            if (index < typingChallenge.introLines.Length)
            {
                dialogueText.text = typingChallenge.introLines[index];
            }
            else
            {
                dialoguePanel.SetActive(false);

                if (isNPC3)
                {
                    ShowChoice();
                }
                else
                {
                    typingChallenge.StartTrial();
                }
            }
        }
        else
        {
            if (index < typingChallenge.repeatLines.Length)
            {
                dialogueText.text = typingChallenge.repeatLines[index];
            }
            else
            {
                dialoguePanel.SetActive(false);

                if (isNPC3)
                {
                    ShowChoice();
                }
                else
                {
                    ShowChoice();
                }
            }
        }
    }

    public void ShowTemporaryMessage(string message)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = message;

        nextButton.SetActive(true);
        nextButtonText.text = "";

        var button = nextButton.GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(CloseDialog);
    }

    public void SetLines(string[] newLines)
    {
        this.currentLines = newLines;
    }

    public void CloseDialog()
    {
        pauseButton.SetActive(true);
        joystick.SetActive(true);
        wordBankButton.SetActive(true);
        dialoguePanel.SetActive(false);
        challengePanel.SetActive(false);
        choicePanel.SetActive(false);
        nextButton.SetActive(true);
    }
}
