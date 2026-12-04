using UnityEngine;
using TMPro;

public class CoinsManager : MonoBehaviour
{

    public static CoinsManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI coinsText;
    public int Coins { get; private set; }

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
        if (amount <= 0)
        { return; }

        Coins += amount;
        UpdateUI();
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || amount > Coins)
        {
            return false; 
        }
        Coins -= amount;
        UpdateUI();
        return true;
    }

    public void SetCoins(int value)
    {
        Coins = Mathf.Max(0, value);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinsText != null)
        {
            coinsText.text = "Coins:" + Coins;
        }
    }
}
