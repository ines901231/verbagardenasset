using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class Question
{
    public string sentence;
    public string highlightWord;
    public string answer;
}

public class TypingChallenge : MonoBehaviour
{
    public TextMeshProUGUI targetWordText;
    public TMP_InputField inputField;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI timerText;
    public DialogueManager dialogueManager;
    public GameObject ChallengePanel;
    public UnityEngine.UI.Button submitButton;
    public GameObject pauseButton;
    public GameObject joystick;
    public GameObject wordBankButton;
    public NPCIndicator npcIndicator;
    public ButtonSound audioManager;

    public enum Mode { Trial, Challenge }
    public Mode currentMode = Mode.Trial;

    public enum Tema { Sekolah, Tubuh, Makanan, Harga }
    public Tema temaNPC;

    private bool trialCompleted = false;

    private float countdownTimer = 0f;  // hitung mundur
    private float elapsedTimer = 0f;    // hitung maju
    public float challengeDuration = 1201f; // lebihin 1 angka biar timer tepat waktu
    private bool isTiming = false;

    private Dictionary<string, string> learnedWords = new Dictionary<string, string>();

    public string[] introLines;
    public string[] repeatLines;

    public List<Question> trialQuestions = new List<Question>();
    public List<Question> challengeQuestions = new List<Question>();

    private int currentIndex = 0;
    private int correctCount = 0;

    private void Start()
    {
        string history = PlayerPrefs.GetString("history", "KOSONG");
        Debug.Log("ISI HISTORY: " + history);
        resultText.text = "";
        LoadData();
        LoadWordBank();
        SetupQuestions();
    }

    void SetupQuestions()
    {
        switch (temaNPC)
        {
            case Tema.Sekolah:
                SetupSekolah();
                break;

            case Tema.Tubuh:
                SetupTubuh();
                break;

            case Tema.Makanan:
                SetupMakanan();
                break;

            case Tema.Harga:
                SetupHarga();
                break;
        }
    }

    void SetupSekolah()
    {
        trialQuestions = new List<Question>()
    {
        new Question { sentence = "buku", highlightWord = "buku", answer = "book" },
        new Question { sentence = "pensil", highlightWord = "pensil", answer = "pencil" },
        new Question { sentence = "pulpen", highlightWord = "pulpen", answer = "pen" },
        new Question { sentence = "penghapus", highlightWord = "penghapus", answer = "eraser" },
        new Question { sentence = "penggaris", highlightWord = "penggaris", answer = "ruler" }
    };

        challengeQuestions = new List<Question>()
    {
        new Question { sentence = "tas sekolah", highlightWord = "tas", answer = "bag" },
        new Question { sentence = "meja kelas", highlightWord = "meja", answer = "table" },
        new Question { sentence = "kursi kelas", highlightWord = "kursi", answer = "chair" },
        new Question { sentence = "papan tulis", highlightWord = "papan", answer = "board" },
        new Question { sentence = "kapur tulis", highlightWord = "kapur", answer = "chalk" },

        new Question { sentence = "ini adalah buku catatan", highlightWord = "buku catatan", answer = "notebook" },
        new Question { sentence = "buku gambar itu besar", highlightWord = "buku gambar", answer = "drawing book" },
        new Question { sentence = "sobek kertas dari buku", highlightWord = "kertas", answer = "paper" },
        new Question { sentence = "gunakan lem pada kertas", highlightWord = "lem", answer = "glue" },
        new Question { sentence = "gunting bagian luar kertas", highlightWord = "gunting", answer = "scissors" },

        new Question { sentence = "pakai krayon berwarna merah untuk mewarnai apel", highlightWord = "krayon", answer = "crayon" },
        new Question { sentence = "pinjam rautan pensil milikmu, dong", highlightWord = "rautan", answer = "sharpener" },
        new Question { sentence = "buka kamus bahasa inggris di menu bank kata", highlightWord = "kamus", answer = "dictionary" },
        new Question { sentence = "peta dunia yang sangat besar dipajang di tembok", highlightWord = "peta", answer = "map" },
        new Question { sentence = "jam dinding sudah menunjukan pukul 9", highlightWord = "jam", answer = "clock" },

        new Question { sentence = "bel jam istirahat juga sudah berbunyi", highlightWord = "bel", answer = "bell" },
        new Question { sentence = "tali sepatu miliku belum diikat", highlightWord = "sepatu", answer = "shoes" },
        new Question { sentence = "aku merasa nyaman pada saat menggunakan kaos kaki ini", highlightWord = "kaos kaki", answer = "socks" },
        new Question { sentence = "pada saat upacara bendera harus menggunakan topi", highlightWord = "topi", answer = "hat" },
        new Question { sentence = "aku melupakan botol airku dirumah", highlightWord = "botol air", answer = "water bottle" }
        };
    }

    void SetupTubuh()
    {
        trialQuestions = new List<Question>()
    {
        new Question { sentence = "kepala", highlightWord = "kepala", answer = "head" },
        new Question { sentence = "rambut", highlightWord = "rambut", answer = "hair" },
        new Question { sentence = "mata", highlightWord = "mata", answer = "eyes" },
        new Question { sentence = "hidung", highlightWord = "hidung", answer = "nose" },
        new Question { sentence = "mulut", highlightWord = "mulut", answer = "mouth" }
    };

        challengeQuestions = new List<Question>()
    {
        new Question { sentence = "sepasang telinga", highlightWord = "telinga", answer = "ears" },
        new Question { sentence = "gigi putih", highlightWord = "gigi", answer = "teeth" },
        new Question { sentence = "lidah merah", highlightWord = "lidah", answer = "tongue" },
        new Question { sentence = "leher panjang", highlightWord = "leher", answer = "neck" },
        new Question { sentence = "bahu tegap", highlightWord = "bahu", answer = "shoulder" },

        new Question { sentence = "angkat tangan kanan", highlightWord = "tangan", answer = "hand" },
        new Question { sentence = "sepuluh jari tangan", highlightWord = "jari", answer = "fingers" },
        new Question { sentence = "kuku ada di jari", highlightWord = "kuku", answer = "nails" },
        new Question { sentence = "otot dada sangat keren", highlightWord = "dada", answer = "chest" },
        new Question { sentence = "perut saya sakit", highlightWord = "perut", answer = "stomach" },

        new Question { sentence = "punggung yang lebar", highlightWord = "punggung", answer = "back" },
        new Question { sentence = "pinggang itu lentur", highlightWord = "pinggang", answer = "waist" },
        new Question { sentence = "kaki digunakan untuk berjalan", highlightWord = "kaki", answer = "leg" },
        new Question { sentence = "lutut membantu kita berlari", highlightWord = "lutut", answer = "knee" },
        new Question { sentence = "kulit menjadi lapisan terluar tubuh", highlightWord = "kulit", answer = "skin" },

        new Question { sentence = "wajah terletak di bagian depan kepala", highlightWord = "wajah", answer = "face" },
        new Question { sentence = "diatas mata terdapat alis", highlightWord = "alis", answer = "eyebrow" },
        new Question { sentence = "dibawah mulut ada dagu", highlightWord = "dagu", answer = "chin" },
        new Question { sentence = "kita bisa menepuk pipi", highlightWord = "pipi", answer = "cheek" },
        new Question { sentence = "angkat lengan kanan jika sudah selesai", highlightWord = "lengan", answer = "arm" }
        };
    }

    void SetupMakanan()
    {
        trialQuestions = new List<Question>()
    {
        new Question { sentence = "nasi", highlightWord = "nasi", answer = "rice" },
        new Question { sentence = "roti", highlightWord = "roti", answer = "bread" },
        new Question { sentence = "telur", highlightWord = "telur", answer = "egg" },
        new Question { sentence = "ayam", highlightWord = "ayam", answer = "chicken" },
        new Question { sentence = "ikan", highlightWord = "ikan", answer = "fish" }
    };

        challengeQuestions = new List<Question>()
    {
        new Question { sentence = "daging sapi", highlightWord = "daging", answer = "meat" },
        new Question { sentence = "mie goreng", highlightWord = "mie", answer = "noodles" },
        new Question { sentence = "sup panas", highlightWord = "sup", answer = "soup" },
        new Question { sentence = "bakso ayam", highlightWord = "bakso", answer = "meatball" },
        new Question { sentence = "sate kambing", highlightWord = "sate", answer = "satay" },

        new Question { sentence = "tahu bulat goreng", highlightWord = "tahu", answer = "tofu" },
        new Question { sentence = "brokoli adalah sayur", highlightWord = "sayur", answer = "vegetable" },
        new Question { sentence = "wortel berwarna oranye", highlightWord = "wortel", answer = "carrot" },
        new Question { sentence = "kentang goreng balado", highlightWord = "kentang", answer = "potato" },
        new Question { sentence = "goreng pisang cokelat", highlightWord = "pisang", answer = "banana" },

        new Question { sentence = "apel segar baru dipetik", highlightWord = "apel", answer = "apple" },
        new Question { sentence = "buah yang berwarna oranye adalah jeruk", highlightWord = "jeruk", answer = "orange" },
        new Question { sentence = "sarapan sereal dengan susu", highlightWord = "susu", answer = "milk" },
        new Question { sentence = "jika merasa haus, minum air", highlightWord = "air", answer = "water" },
        new Question { sentence = "daun teh dapat dikelola menjadi minuman", highlightWord = "teh", answer = "tea" },

        new Question { sentence = "bahan utama dalam pembuatan jus adalah buah", highlightWord = "jus", answer = "juice" },
        new Question { sentence = "membuat kue harus dimulai dengan membuat adonan", highlightWord = "kue", answer = "cake" },
        new Question { sentence = "biskuit paling enak jika dicelup ke susu", highlightWord = "biskuit", answer = "biscuit" },
        new Question { sentence = "cokelat dibuat dari buah yang bernama cokelat", highlightWord = "cokelat", answer = "chocolate" },
        new Question { sentence = "permen terasa manis, namun berbahaya untuk gigi", highlightWord = "permen", answer = "candy" }
    };
    }

    void SetupHarga()
    {
        trialQuestions = new List<Question>()
    {
        new Question { sentence = "satu", highlightWord = "satu", answer = "one" },
        new Question { sentence = "dua", highlightWord = "dua", answer = "two" },
        new Question { sentence = "tiga", highlightWord = "tiga", answer = "three" },
        new Question { sentence = "empat", highlightWord = "empat", answer = "four" },
        new Question { sentence = "lima", highlightWord = "lima", answer = "five" }
    };

        challengeQuestions = new List<Question>()
    {
        new Question { sentence = "enam", highlightWord = "enam", answer = "six" },
        new Question { sentence = "tujuh", highlightWord = "tujuh", answer = "seven" },
        new Question { sentence = "delapan", highlightWord = "delapan", answer = "eight" },
        new Question { sentence = "sembilan", highlightWord = "sembilan", answer = "nine" },
        new Question { sentence = "sepuluh", highlightWord = "sepuluh", answer = "ten" },

        new Question { sentence = "sebelas", highlightWord = "sebelas", answer = "eleven" },
        new Question { sentence = "dua belas", highlightWord = "dua belas", answer = "twelve" },
        new Question { sentence = "tiga belas", highlightWord = "tiga belas", answer = "thirteen" },
        new Question { sentence = "empat belas", highlightWord = "empat belas", answer = "fourteen" },
        new Question { sentence = "lima belas", highlightWord = "lima belas", answer = "fifteen" },

        new Question { sentence = "dua puluh", highlightWord = "dua puluh", answer = "twenty" },
        new Question { sentence = "tiga puluh", highlightWord = "tiga puluh", answer = "thirty" },
        new Question { sentence = "empat puluh", highlightWord = "empat puluh", answer = "forty" },
        new Question { sentence = "lima puluh", highlightWord = "lima puluh", answer = "fifty" },
        new Question { sentence = "seratus", highlightWord = "seratus", answer = "one hundred" },

        new Question { sentence = "dua ratus", highlightWord = "dua ratus", answer = "two hundred" },
        new Question { sentence = "seribu", highlightWord = "seribu", answer = "one thousand" },
        new Question { sentence = "dua ribu", highlightWord = "dua ribu", answer = "two thousand" },
        new Question { sentence = "seratus ribu", highlightWord = "seratus ribu", answer = "one hundred thousand" },
        new Question { sentence = "nol", highlightWord = "nol", answer = "zero" }
    };
    }

    Question GetCurrentQuestion()
    {
        if (currentMode == Mode.Trial)
        {
            if (currentIndex >= trialQuestions.Count)
                return null;

            return trialQuestions[currentIndex];
        }
        else
        {
            if (currentIndex >= challengeQuestions.Count)
                return null;

            return challengeQuestions[currentIndex];
        }
    }

    string FormatQuestion(Question q)
    {
        return q.sentence.Replace(
            q.highlightWord,
            "<color=yellow><b><u>" + q.highlightWord + "</u></b></color>"
        );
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
                EndSession(); // waktu habis
            }

            UpdateTimerUI();
        }
    }

    public void StartTrial()
    {
        currentMode = Mode.Trial;
        StartSession();
    }

    public void StartChallengeMode()
    {
        currentMode = Mode.Challenge;
        StartSession();
    }

    void StartSession()
    {
        SetupQuestions();
        currentIndex = 0;
        correctCount = 0;
        inputField.text = "";

        if (submitButton != null)
        {
            submitButton.onClick.RemoveAllListeners(); // reset
            submitButton.onClick.AddListener(CheckAnswer); // assign ke NPC ini
        }

        if (currentMode == Mode.Challenge)
        {
            countdownTimer = challengeDuration;
            elapsedTimer = 0f;
            isTiming = true;

            if (timerText != null)
                timerText.gameObject.SetActive(true);
        }
        else
        {
            isTiming = false;

            if (timerText != null)
                timerText.gameObject.SetActive(false);
        }

        ChallengePanel.SetActive(true);
        pauseButton.SetActive(false);
        joystick.SetActive(false);
        wordBankButton.SetActive(false);

        var q = GetCurrentQuestion();
        if (q == null)
        {
            Debug.LogError("Question NULL di tema: " + temaNPC);
            return;
        }

        targetWordText.text = FormatQuestion(q);
        UpdateProgress();
        UpdateTimerUI();
    }

    public void CheckAnswer()
    {
        var q = GetCurrentQuestion();

        if (q == null)
        {
            Debug.LogError("Question NULL di CheckAnswer! Tema: " + temaNPC);
            return;
        }

        if (inputField == null)
        {
            Debug.LogError("InputField NULL!");
            return;
        }

        bool isCorrect = inputField.text.ToLower() == q.answer;

        if (isCorrect)
        {
            audioManager.PlayCorrect();

            resultText.text = "Benar!";
            resultText.color = Color.green;
            correctCount++;

            string id = q.highlightWord;
            string en = q.answer;

            learnedWords[id] = en;
            SaveWordBank();
        }
        else
        {
            audioManager.PlayWrong();

            resultText.text = "Salah!";
            resultText.color = Color.red;
        }

        inputField.text = "";

        Debug.Log("Index: " + currentIndex +
                  " | TrialCount: " + trialQuestions.Count +
                  " | Tema: " + temaNPC);

        Invoke(nameof(CloseChallenge), 1f);
    }

    void CloseChallenge()
    {
        resultText.text = "";
        currentIndex++;

        if (currentIndex < GetLength())
        {
            var q = GetCurrentQuestion();
            if (q != null)
            {
                targetWordText.text = FormatQuestion(q);
                UpdateProgress();
            }
            else
            {
                EndSession();
            }
        }
        else
        {
            EndSession();
        }
    }

    void EndSession()
    {
        ChallengePanel.SetActive(false);
        pauseButton.SetActive(true);
        joystick.SetActive(true);
        wordBankButton.SetActive(true);
        isTiming = false;

        string history = PlayerPrefs.GetString("history", "");

        string modeLabel = currentMode == Mode.Challenge ? "CH" : "TR";

        string newEntry =
            temaNPC + "|" +
            modeLabel + "|" +
            correctCount + "/" + GetLength() + "|" +
            FormatTime(elapsedTimer) + "|" +
            System.DateTime.Now.ToString("dd/MM HH:mm");

        history += newEntry + "#";

        PlayerPrefs.SetString("history", history);
        PlayerPrefs.Save();

        if (currentMode == Mode.Trial)
        {
            trialCompleted = true;
            SaveData();
            dialogueManager.ShowTemporaryMessage("Trial selesai! Skor: " + correctCount + "/" + GetLength());
        }
        else
        {
            string sisaWaktu = FormatTime(countdownTimer);
            string waktuDipakai = FormatTime(elapsedTimer);
            dialogueManager.ShowTemporaryMessage(
                "Challenge selesai!\n" +
                "Skor: " + correctCount + "/" + GetLength() +
                "\nSisa Waktu: " + sisaWaktu +
                "\nWaktu Dipakai: " + waktuDipakai
            );
        }

        if (npcIndicator != null)
        {
            npcIndicator.isCompleted = true;
        }
    }

    void UpdateProgress()
    {
        if (progressText != null)
        {
            progressText.text = "Soal " + (currentIndex + 1) + " / " + GetLength();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = FormatTime(countdownTimer);
        }
    }

    string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60);
        int seconds = Mathf.FloorToInt(t % 60);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    void SaveWordBank()
    {
        string data = "";
        foreach (var pair in learnedWords)
        {
            data += pair.Key + ":" + pair.Value + "|";
        }

        string key = "wordBank_" + temaNPC.ToString();

        PlayerPrefs.SetString(key, data);
        PlayerPrefs.Save();
    }

    void LoadWordBank()
    {
        string key = "wordBank_" + temaNPC.ToString();

        string data = PlayerPrefs.GetString(key, "");

        if (!string.IsNullOrEmpty(data))
        {
            string[] entries = data.Split('|');

            foreach (string entry in entries)
            {
                if (string.IsNullOrEmpty(entry))
                    continue;

                string[] pair = entry.Split(':');

                if (pair.Length == 2)
                {
                    learnedWords[pair[0]] = pair[1];
                }
            }
        }
    }

    public Dictionary<string, string> GetLearnedWords()
    {
        return learnedWords;
    }

    int GetLength()
    {
        return currentMode == Mode.Trial
            ? trialQuestions.Count
            : challengeQuestions.Count;
    }

    public bool IsTrialCompleted()
    {
        return trialCompleted;
    }

    void SaveData()
    {
        string key = "trialCompleted_" + temaNPC.ToString();
        PlayerPrefs.SetInt(key, trialCompleted ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadData()
    {
        string key = "trialCompleted_" + temaNPC.ToString();
        trialCompleted = PlayerPrefs.GetInt(key, 0) == 1;
    }

    //public void ResetAllData()
    //{
    //    PlayerPrefs.DeleteAll();
    //    PlayerPrefs.Save();

    //    Debug.Log("Data dihapus!");
    //}
}
