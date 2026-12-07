using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text lineText;

    private string[] currentLines;
    private int index;
    private int openedFrame = -1;
    public int ClosedFrame { get; private set; } = -1;
    private System.Action onFinished;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Open(string npcName, string[] lines, System.Action finishedCallback = null)
    {
        if (lines == null || lines.Length == 0) return; // protection from empty input

        currentLines = lines;
        onFinished = finishedCallback;
        index = 0;
        nameText.text = npcName;
        lineText.text = currentLines[0];   // FIRST line is shown immediately
        panel.SetActive(true);
        IsOpen = true;
        openedFrame = Time.frameCount;     // remember the frame when we opened
    }

    void Update()
    {
        if (!IsOpen) return;

        // Ignore the same key press that opened the dialogue
        if (Time.frameCount == openedFrame) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            index++;
            if (index >= currentLines.Length)
                Close();
            else
                lineText.text = currentLines[index];
        }
    }

   
     private void Close()
    {
        panel.SetActive(false);
        IsOpen = false;
        ClosedFrame = Time.frameCount;   // remember the frame when we closed
        var cb = onFinished;
        onFinished = null;
        cb?.Invoke();   // give the item AFTER the dialogue ends
    }
}
