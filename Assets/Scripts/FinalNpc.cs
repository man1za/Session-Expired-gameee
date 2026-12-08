using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalNpc : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject hint;
    [SerializeField] private MonoBehaviour[] disableWhileTalking;
    [SerializeField] private string menuScene = "StartMenu";

    [TextArea]
    [SerializeField]
    private string[] goodLines =
    {
        "You made it. You have every piece.",
        "The session is restored. Go home."
    };

    [TextArea]
    [SerializeField]
    private string[] badLines =
    {
        "You are not ready. Some pieces are missing.",
        "Wake up and try again."
    };

    private bool playerNear, talking, good;
    private string[] lines;
    private int index;

    private void Start()
    {
        dialoguePanel.SetActive(false);
        if (hint != null) hint.SetActive(false);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (!talking)
        {
            if (playerNear) StartTalk();
        }
        else
        {
            Next();
        }
    }

    private void StartTalk()
    {
        var progress = StoryProgress.Instance;
        good = progress != null && progress.HasAllItems();
        lines = good ? goodLines : badLines;
        index = 0;
        talking = true;

        if (hint != null) hint.SetActive(false);
        dialoguePanel.SetActive(true);
        dialogueText.text = lines[index];
        SetPlayerControl(false);
    }

    private void Next()
    {
        index++;
        if (index < lines.Length)
        {
            dialogueText.text = lines[index];
            return;
        }
        Finish();
    }

    private void Finish()
    {
        var progress = StoryProgress.Instance;

        if (good)
        {
            if (progress != null) progress.GameCompleted = true;
            // SaveSystem.Save();  
            SetPlayerControl(true);
            SceneManager.LoadScene("Apartment");   
            return;
        }

        if (progress != null) progress.ResetAll();
        SetPlayerControl(true);
        SceneManager.LoadScene(menuScene);         
    }

    private void SetPlayerControl(bool enabled)
    {
        foreach (var script in disableWhileTalking)
            if (script != null) script.enabled = enabled;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = true;
        if (hint != null && !talking) hint.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        if (hint != null) hint.SetActive(false);
    }
}