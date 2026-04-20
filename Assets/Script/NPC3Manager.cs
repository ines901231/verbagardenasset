using UnityEngine;
using System.Collections.Generic;

public class NPC3Manager : MonoBehaviour
{
    public static NPC3Manager Instance;
    public DialogueManager dialogueManager;
    public enum Mode { Trial, Challenge }
    public Mode currentMode = Mode.Trial;
    public TMPro.TextMeshProUGUI progressText;
    public TMPro.TextMeshProUGUI timerText;

    public float countdownTimer = 0f;
    public float elapsedTimer = 0f;
    public float challengeDuration = 1201f;
    private bool isTiming = false;

    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;

    public bool hasInteracted = false;
    public string[] firstLines;
    public string[] repeatLines;

    public GameObject modeSelectionPanel;
    public GameObject npc3HUD;

    public List<FoodObject> foodObjects;
    public List<FoodObject> allFoods; 
    public List<FoodObject> activeFoods;
    public List<FoodObject> trialFoods;
    public List<FoodObject> challengeFoods;

    public int batchSize = 5;
    private int currentIndex = 0;

    public int totalAnswered = 0;
    public int correctCount = 0;
    public bool isPlaying = true;
    public CameraController cameraController;
    public GameObject[] objectsToHide;

    private Dictionary<string, string> learnedWords = new Dictionary<string, string>();

    public NPCIndicator npcIndicator;
    string saveKey = "npc3_interacted";

    void Awake()
    {
        Instance = this;
        hasInteracted = PlayerPrefs.GetInt(saveKey, 0) == 1;

        if (activeFoods == null)
            activeFoods = new List<FoodObject>();

        LoadWordBank();
    }

    public void StartTrial()
    {
        currentMode = Mode.Trial;
        StartChallenge();
    }

    public void StartChallengeMode()
    {
        currentMode = Mode.Challenge;
        StartChallenge();
    }

    void Update()
    {
        if (isTiming)
        {
            countdownTimer -= Time.deltaTime;
            elapsedTimer += Time.deltaTime;

            if (countdownTimer <= 0f)
            {
                countdownTimer = 0f;
                EndChallenge();
            }

            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(countdownTimer / 60);
            int seconds = Mathf.FloorToInt(countdownTimer % 60);
            timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
        }
    }

    string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60);
        int seconds = Mathf.FloorToInt(t % 60);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    public void StartChallenge()
    {
        pauseButton.SetActive(false);
        joystick.SetActive(false);
        wordBankButton.SetActive(false);
        npc3HUD.SetActive(true);

        if (currentMode == Mode.Trial)
        {
            allFoods = trialFoods;
        }
        else
        {
            allFoods = challengeFoods;
        }

        totalAnswered = 0;
        currentIndex = 0;
        correctCount = 0;

        countdownTimer = challengeDuration;
        elapsedTimer = 0f;

        isPlaying = true;

        if (currentMode == Mode.Challenge)
        {
            isTiming = true;
            timerText.gameObject.SetActive(true);
        }
        else
        {
            isTiming = false;
        }

        foreach (var obj in allFoods)
        {
            obj.gameObject.SetActive(false);
            obj.ResetObject();
        }

        foreach (GameObject obj in objectsToHide)
        {
            obj.SetActive(false);
        }

        if (npcIndicator != null)
        {
            npcIndicator.isCompleted = true;
        }

        SpawnBatch();
        cameraController.ZoomIn();
        UpdateProgress();
    }

    void SpawnBatch()
    {
        activeFoods.Clear();

        for (int i = 0; i < batchSize; i++)
        {
            if (currentIndex >= allFoods.Count) break;

            FoodObject obj = allFoods[currentIndex];
            obj.gameObject.SetActive(false);
            obj.gameObject.SetActive(true);

            activeFoods.Add(obj);
            currentIndex++;
        }
    }

    public void SubmitAnswer(FoodObject obj, string input)
    {
        if (obj.isAnswered) return;

        if (input.ToLower() == obj.correctAnswer.ToLower())
        {
            obj.MarkCorrect();
            correctCount++;

            learnedWords[obj.objectName] = obj.correctAnswer;
            SaveWordBank();
        }
        else
        {
            obj.MarkWrong();
        }

        obj.isAnswered = true;
        totalAnswered++;

        UpdateProgress();
        CheckBatchComplete();
        Debug.Log("SAVE: " + obj.objectName + " -> " + obj.correctAnswer);
    }

    void UpdateProgress()
    {
        if (progressText != null)
        {
            progressText.text = "Total " + totalAnswered + " / " + allFoods.Count;
        }
    }

    void CheckBatchComplete()
    {
        Debug.Log("ActiveFoods count: " + activeFoods.Count);

        bool allDone = true;

        foreach (var obj in activeFoods)
        {
            if (!obj.isAnswered)
            {
                allDone = false;
                break;
            }
        }

        if (allDone)
        {
            Debug.Log("BATCH SELESAI");
            NextBatch();
        }
    }

    void NextBatch()
    {
        foreach (var obj in activeFoods)
        {
            obj.gameObject.SetActive(false);
        }

        if (currentIndex >= allFoods.Count)
        {
            EndChallenge();
            return;
        }

        SpawnBatch();
    }

    void EndChallenge()
    {
        isTiming = false;

        cameraController.ResetCamera();

        pauseButton.SetActive(true);
        joystick.SetActive(true);
        wordBankButton.SetActive(true);
        npc3HUD.SetActive(false);

        string result =
            "Challenge selesai!\n" +
            "Skor: " + correctCount + "/" + allFoods.Count +
            "\nWaktu Dipakai: " + FormatTime(elapsedTimer);

        string history = PlayerPrefs.GetString("history", "");

        string modeLabel = currentMode == Mode.Challenge ? "CH" : "TR";

        string newEntry =
            "Makanan|" +
            modeLabel + "|" +
            correctCount + "/" + allFoods.Count + "|" +
            FormatTime(elapsedTimer) + "|" +
            System.DateTime.Now.ToString("dd/MM HH:mm");

        history += newEntry + "#";

        PlayerPrefs.SetString("history", history);
        PlayerPrefs.Save();

        dialogueManager.ShowTemporaryMessage(result);
        Debug.Log("dialogueManager: " + dialogueManager);
        Debug.Log("cameraController: " + cameraController);

        foreach (GameObject obj in objectsToHide)
        {
            obj.SetActive(true);
        }
    }

    void LoadWordBank()
    {
        string key = "wordBank_Makanan";
        string data = PlayerPrefs.GetString(key, "");

        if (!string.IsNullOrEmpty(data))
        {
            string[] entries = data.Split('|');

            foreach (string entry in entries)
            {
                if (string.IsNullOrEmpty(entry)) continue;

                string[] pair = entry.Split(':');

                if (pair.Length == 2)
                {
                    learnedWords[pair[0]] = pair[1];
                }
            }
        }
    }

    void SaveWordBank()
    {
        string data = "";

        foreach (var pair in learnedWords)
        {
            data += pair.Key + ":" + pair.Value + "|";
        }

        string key = "wordBank_Makanan";

        PlayerPrefs.SetString(key, data);
        PlayerPrefs.Save();
    }
}