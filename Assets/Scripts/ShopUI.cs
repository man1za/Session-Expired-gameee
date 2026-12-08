using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button[] buyButtons;
    [SerializeField] private TMP_Text[] buyButtonLabels;
    [SerializeField] private int itemPrice = 10;
    [Tooltip("Скрипты движения и камеры игрока, их отключим, пока магазин открыт")]
    [SerializeField] private MonoBehaviour[] disableWhileOpen;

    private readonly string[] itemIds = { "story_item_1", "story_item_2", "story_item_3" };

    public bool IsOpen { get; private set; }

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void Open()
    {
        IsOpen = true;
        panel.SetActive(true);
        messageText.text = "";
        Refresh();
        SetPlayerControl(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        SetPlayerControl(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void BuyItem(int index)
    {
        var progress = StoryProgress.Instance;
        if (progress == null || index < 0 || index >= itemIds.Length) return;

        string id = itemIds[index];

        if (progress.HasStoryItem(id)) { messageText.text = "You already have this item."; return; }
        if (!progress.TrySpendCoins(itemPrice)) { messageText.text = "Not enough coins."; return; }

        progress.AddStoryItem(id);
        messageText.text = "Item purchased!";
      
        Refresh();
    }

    private void Refresh()
    {
        var progress = StoryProgress.Instance;
        coinsText.text = "Coins: " + (progress != null ? progress.Coins : 0);

        for (int i = 0; i < buyButtons.Length && i < itemIds.Length; i++)
        {
            bool owned = progress != null && progress.HasStoryItem(itemIds[i]);
            buyButtons[i].interactable = !owned;
            buyButtonLabels[i].text = owned
                ? "Item " + (i + 1) + ": OWNED"
                : "Buy item " + (i + 1) + " (" + itemPrice + " coins)";
        }
    }

    private void SetPlayerControl(bool enabled)
    {
        foreach (var script in disableWhileOpen)
            if (script != null) script.enabled = enabled;
    }
}