using System.Collections.Generic;
using UnityEngine;

public class StoryProgress : MonoBehaviour
{
    public static StoryProgress Instance { get; private set; }

    private readonly HashSet<string> items = new HashSet<string>();
    public int Coins { get; private set; }

    void Awake()
    {
        // Only one instance may exist
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool HasStoryItem(string id) => items.Contains(id);
    public int ItemCount => items.Count;

    public void AddStoryItem(string id)
    {
        if (!string.IsNullOrEmpty(id)) items.Add(id);
    }

    public void AddCoins(int amount)
    {
        if (amount > 0) Coins += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || amount > Coins) return false;
        Coins -= amount;
        return true;
    }
}