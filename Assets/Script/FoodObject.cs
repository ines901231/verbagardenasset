using UnityEngine;
using UnityEngine.EventSystems;

public class FoodObject : MonoBehaviour, IPointerClickHandler
{
    public string correctAnswer;
    public string objectName; 
    public bool isAnswered = false;
    public Sprite previewImage;
    [TextArea]
    public string description;

    public void OnPointerClick(PointerEventData eventData)
    {
        InputUIController.Instance.ShowInput(this);
        if (!NPC3Manager.Instance.isPlaying) return;
        if (isAnswered) return;

        Debug.Log("OBJECT DIKLIK: " + gameObject.name);

        InputUIController.Instance.OpenInput(this);

        if (isAnswered)
        {
            Debug.Log("Sudah dijawab, tidak bisa diulang");
            return;
        }
    }

    public void MarkCorrect()
    {
        isAnswered = true;
        GetComponent<Renderer>().material.color = Color.green;
    }

    public void MarkWrong()
    {
        GetComponent<Renderer>().material.color = Color.red;
    }

    public void ResetObject()
    {
        isAnswered = false;
        GetComponent<Renderer>().material.color = Color.white;
    }
}