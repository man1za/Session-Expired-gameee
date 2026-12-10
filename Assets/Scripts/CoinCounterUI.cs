using UnityEngine;
using TMPro;

public class CoinCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;

    void Update()
    {
        if (coinText == null || StoryProgress.Instance == null) return;
        coinText.text = "Coins: " + StoryProgress.Instance.Coins;
    }
}