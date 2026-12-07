using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class StoryNpc : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private string npcName = "Old Traveler";
    [SerializeField] private string itemId = "story_item_1";
    [SerializeField] private string itemMessage = "You collected a chocolate bar";
    [SerializeField] private Sprite itemIcon;

    [Header("Dialogue")]
    [SerializeField, TextArea(2, 4)] private string[] firstLines;
    [SerializeField, TextArea(2, 4)] private string[] afterLines;

    [Header("UI")]
    [SerializeField] private TMP_Text interactPrompt;

    private bool playerInRange;

    void Reset()
    {
        // Automatically make the collider a trigger when the script is added
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Start()
    {
        if (interactPrompt != null) interactPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange) return;
        if (DialogueUI.Instance == null || StoryProgress.Instance == null) return;

        bool dialogueOpen = DialogueUI.Instance.IsOpen;
        if (interactPrompt != null) interactPrompt.gameObject.SetActive(!dialogueOpen);

        if (!dialogueOpen && Time.frameCount != DialogueUI.Instance.ClosedFrame && Input.GetKeyDown(KeyCode.E))
        {
            if (StoryProgress.Instance.HasStoryItem(itemId))
            {
                DialogueUI.Instance.Open(npcName, afterLines);
            }
            else
            {
                DialogueUI.Instance.Open(npcName, firstLines, () =>
                {
                    StoryProgress.Instance.AddStoryItem(itemId);
                    StoryProgress.Instance.SaveGame();
                    ItemPopup.Instance?.Show(itemMessage, itemIcon);
                });
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (interactPrompt != null) interactPrompt.gameObject.SetActive(false);
    }
}