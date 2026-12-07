using UnityEngine;

public class ComputerInteract : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject hintText;
    [Tooltip("Player movement/camera scripts to disable while the menu is open")]
    [SerializeField] private Behaviour[] disableWhileOpen;

    private bool playerInRange;
    private bool isOpen;

    private void Start()
    {
        hintText.SetActive(false);
        SetOpen(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        hintText.SetActive(!isOpen);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        hintText.SetActive(false);
    }

    private void Update()
    {
        if (!isOpen && playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(true);
        }
        else if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            SetOpen(false);
        }
    }

    public void Close()
    {
        SetOpen(false);
    }

    private void SetOpen(bool open)
    {
        isOpen = open;
        menuPanel.SetActive(open);
        hintText.SetActive(!open && playerInRange);

        foreach (var b in disableWhileOpen)
        {
            if (b != null) b.enabled = !open;
        }

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }
}