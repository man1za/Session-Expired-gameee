using UnityEngine;
using TMPro;

public class CoinsManager : MonoBehaviour
{
    public static CoinsManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI coinsText;

    // Coins are stored in StoryProgress, this script only shows them on screen
    public int Coins
    {
        get
        {
            return StoryProgress.Instance != null ? StoryProgress.Instance.Coins : 0;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        if (StoryProgress.Instance != null)
            StoryProgress.Instance.AddCoins(amount);

        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (StoryProgress.Instance == null) return false;

        bool ok = StoryProgress.Instance.SpendCoins(amount);
        UpdateUI();
        return ok;
    }

    void UpdateUI()
    {
        if (coinsText != null)
        {
            coinsText.text = "Coins:" + Coins;
        }
    }
}