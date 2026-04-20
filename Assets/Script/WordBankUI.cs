using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public TypingChallenge typingChallenge;
    public GameObject openButton;
    public GameObject pauseButton;
    public GameObject joystick;

    private int currentPage = 0;
    public int itemsPerPage = 10;
    public TextMeshProUGUI leftText;
    public TextMeshProUGUI rightText;
    public TextMeshProUGUI textTheme;
    public TextMeshProUGUI themeProgress;
    public TextMeshProUGUI totalWordText;
    public GameObject unlearnedPanel;
    public TextMeshProUGUI unlearnedText;

    public AudioSource audioSource;
    public GameObject wordItemPrefab;
    public Transform contentParent;
    public Transform leftParent;
    public Transform rightParent;

    public List<string> words;
    public List<AudioClip> clips;

    private Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();

    private void Start()
    {
        for (int i = 0; i < words.Count && i < clips.Count; i++)
        {
            audioDict[words[i]] = clips[i];
        }
    }

    public void ShowWordBank()
    {
        gameObject.SetActive(true);
        pauseButton.SetActive(false);
        joystick.SetActive(false);

        if (openButton != null)
            openButton.SetActive(false);

        currentPage = 0; 

        UpdatePage();
        UpdateThemeProgress();
        UpdateTotalWords();
    }

    void UpdatePage()
    {
        foreach (Transform child in leftParent)
            Destroy(child.gameObject);
        foreach (Transform child in rightParent)
            Destroy(child.gameObject);

        var allWords = GetAllWords();
        var learned = LoadAllWords();

        int start = currentPage * itemsPerPage;
        int end = Mathf.Min(start + itemsPerPage, allWords.Count);

        int half = itemsPerPage / 2;

        for (int i = start; i < end; i++)
        {
            Transform targetParent = (i - start) < half ? leftParent : rightParent;

            GameObject item = Instantiate(wordItemPrefab, targetParent);

            var text = item.GetComponentInChildren<TextMeshProUGUI>();

            string word = allWords[i];

            text.text = word;

            if (learned.ContainsValue(word))
            {
                text.color = Color.black;
            }
            else
            {
                text.color = new Color(0.85f, 0.85f, 0.85f);
            }

            item.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                PlayAudio(word);
            });
        }
    }

    public void NextPage()
    {
        int totalItems = GetAllWords().Count;
        int maxPage = (totalItems - 1) / itemsPerPage;

        if (currentPage < maxPage)
        {
            currentPage++;
            UpdatePage();
        }
    }

    public void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdatePage();
        }
    }

    public void PlayAudio(string word)
    {
        if (audioDict.ContainsKey(word))
        {
            audioSource.PlayOneShot(audioDict[word]);
        }
    }

    public void CloseWordBank()
    {
        gameObject.SetActive(false);
        pauseButton.SetActive(true);
        joystick.SetActive(true);

        if (openButton != null)
            openButton.SetActive(true);
    }

    void UpdateThemeProgress()
    {
        string[] themes = { "Sekolah", "Tubuh", "Makanan", "Harga" };

        textTheme.text = "Tema";

        string result = "";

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

            result += theme + ": " + count + " / 25\n";
        }

        themeProgress.text = result;
    }

    void UpdateTotalWords()
    {
        int total = LoadAllWords().Count;
        totalWordText.text = "" + total;
    }

    Dictionary<string, string> LoadAllWords()
    {
        Dictionary<string, string> result = new Dictionary<string, string>();

        string[] themes = { "Sekolah", "Tubuh", "Makanan", "Harga" };

        foreach (string theme in themes)
        {
            string key = "wordBank_" + theme;
            string data = PlayerPrefs.GetString(key, "");

            if (string.IsNullOrEmpty(data))
                continue;

            string[] entries = data.Split('|');

            foreach (string entry in entries)
            {
                if (string.IsNullOrEmpty(entry))
                    continue;

                string[] pair = entry.Split(':');

                if (pair.Length == 2)
                {
                    result[pair[0]] = pair[1];
                }
            }
        }

        return result;
    }

    List<string> GetUnlearnedWords()
    {
        List<string> allWords = new List<string>()
    {
        // SEKOLAH
        "book","pencil","pen","eraser","ruler","bag","table","chair","board","chalk",
        "notebook","drawing book","paper","glue","scissors","crayon","sharpener","dictionary","map","clock",
        "bell","shoes","socks","hat","water bottle",

        // TUBUH
        "head","hair","eye","nose","mouth","ears","teeth","tongue","neck","shoulder",
        "hand","fingers","nails","chest","stomach","back","waist","leg","knee","skin",
        "face","eyebrow","chin","cheek","arm",

        // MAKANAN
        "rice","bread","egg","chicken","fish","meat","noodles","soup","meatball","satay",
        "tofu","vegetable","carrot","potato","banana","apple","orange","milk","water","tea",
        "juice","cake","biscuit","chocolate","candy",

        // HARGA
        "zero","one","two","three","four","five","six","seven","eight","nine",
        "ten","eleven","twelve","thirteen","fourteen","fifteen","twenty","thirty","forty","fifty",
        "one hundred","two hundred","one thousand","two thousand","one hundred thousand"
    };

        var learned = LoadAllWords();

        List<string> result = new List<string>();

        foreach (var word in allWords)
        {
            if (!learned.ContainsValue(word))
            {
                result.Add(word);
            }
        }

        for (int i = 0; i < result.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, result.Count);
            var temp = result[i];
            result[i] = result[rand];
            result[rand] = temp;
        }

        return result;
    }

    List<string> GetAllWords()
    {
        return new List<string>()
    {
        "book","pencil","pen","eraser","ruler","bag","table","chair","board","chalk",
        "notebook","drawing book","paper","glue","scissors","crayon","sharpener","dictionary","map","clock",
        "bell","shoes","socks","hat","water bottle",

        "head","hair","eyes","nose","mouth","ears","teeth","tongue","neck","shoulder",
        "hand","fingers","nails","chest","stomach","back","waist","leg","knee","skin",
        "face","eyebrow","chin","cheek","arm",

        "rice","bread","egg","chicken","fish","meat","noodle","soup","meatball","satay",
        "tofu","vegetable","carrot","potato","banana","apple","orange","milk","water","tea",
        "juice","cake","biscuit","chocolate","candy",

        "zero","one","two","three","four","five","six","seven","eight","nine",
        "ten","eleven","twelve","thirteen","fourteen","fifteen","twenty","thirty","forty","fifty",
        "one hundred","two hundred","one thousand","two thousand","one hundred thousand"
    };
    }

    public void ShowUnlearnedWords()
    {
        foreach (Transform child in leftParent)
            Destroy(child.gameObject);
        foreach (Transform child in rightParent)
            Destroy(child.gameObject);

        var list = GetUnlearnedWords();

        int half = itemsPerPage / 2;

        for (int i = 0; i < Mathf.Min(itemsPerPage, list.Count); i++)
        {
            Transform targetParent = i < half ? leftParent : rightParent;

            GameObject item = Instantiate(wordItemPrefab, targetParent);

            var text = item.GetComponentInChildren<TextMeshProUGUI>();
            text.text = list[i];
        }
    }

    public void ShowUnlearnedPanel()
    {
        unlearnedPanel.SetActive(true);

        var list = GetUnlearnedWords();

        unlearnedText.text = "";

        int maxShow = 10;

        for (int i = 0; i < Mathf.Min(maxShow, list.Count); i++)
        {
            unlearnedText.text += list[i] + "\n";
        }
    }

    public void CloseUnlearnedPanel()
    {
        unlearnedPanel.SetActive(false);
    }
}
