using UnityEngine;
using TMPro;

public class InputUIController : MonoBehaviour
{
    public static InputUIController Instance;

    public GameObject panel;
    public TMP_InputField inputField;
    public TMPro.TextMeshProUGUI descriptionText;

    private FoodObject currentObject;
    public Transform previewPoint;
    private GameObject currentPreview;
    public UnityEngine.UI.Image previewImage;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void OpenInput(FoodObject obj)
    {
        currentObject = obj;
        panel.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();
    }

    public void ShowInput(FoodObject obj)
    {
        currentObject = obj;

        gameObject.SetActive(true);
        inputField.text = "";

        descriptionText.text = obj.description;

        previewImage.sprite = obj.previewImage;
        previewImage.gameObject.SetActive(true);
    }

    public void Submit()
    {
        string input = inputField.text;

        NPC3Manager.Instance.SubmitAnswer(currentObject, input);

        panel.SetActive(false);
    }
}