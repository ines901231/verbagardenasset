using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    public GameObject interactButton;
    public DialogueManager dialogueManager;
    public TypingChallenge typingChallenge;
    private bool PlayerInRange;
    public Sprite npcImage;

    public HistoryManager historyManager;
    public bool isHistoryNPC = false;

    public bool isNPC3 = false;
    public NPC3Manager npc3Manager;

    public bool isFinishObject = false;
    public FinishGameManager finishManager;

    void Start()
    {
        interactButton.SetActive(false);
    }
    public void Interact()
    {
        Debug.Log("INTERACT TERPANGGIL");

        if (PlayerInRange)
        {
            interactButton.SetActive(false);

            if (isFinishObject)
            {
                finishManager.OnInteractFinish();
                return;
            }

            if (isHistoryNPC)
            {
                Debug.Log("INI HISTORY NPC");
                historyManager.ShowHistory();
                return;
            }

            if (isNPC3)
            {
                dialogueManager.SetNPC3Manager(npc3Manager);

                if (!npc3Manager.hasInteracted)
                {
                    npc3Manager.currentMode = NPC3Manager.Mode.Trial; // optional
                    dialogueManager.SetLines(npc3Manager.firstLines);
                }
                else
                {
                    dialogueManager.SetLines(npc3Manager.repeatLines);
                }

                dialogueManager.StartDialogue(npcImage);
                return;
            }

            dialogueManager.SetTypingChallenge(typingChallenge);
            dialogueManager.StartDialogue(npcImage);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = true;
            interactButton.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;
            interactButton.SetActive(false);
        }
    }
}
