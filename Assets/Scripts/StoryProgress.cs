using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        if (amount > 0)
        {
            Coins += amount;
            SaveGame();
        }
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || amount > Coins) return false;
        Coins -= amount;
        return true;
    }

    // ---------- Save / Load ----------

    public SaveData ToSaveData()
    {
        SaveData data = new SaveData();
        data.coins = Coins;
        data.storyItems = new List<string>(items);
        data.sceneName = SceneManager.GetActiveScene().name;
        return data;
    }

    public void ApplySaveData(SaveData data)
    {
        Coins = Mathf.Max(0, data.coins);
        items.Clear();
        foreach (string id in data.storyItems)
        {
            if (!string.IsNullOrEmpty(id)) items.Add(id);
        }
    }

    public void ResetProgress()
    {
        Coins = 0;
        items.Clear();
    }

    public void SaveGame()
    {
        SaveSystem.Save(ToSaveData());
    }

    public bool GameCompleted;

    public bool HasAllItems()
    {
        return HasStoryItem("story_item_1")
            && HasStoryItem("story_item_2")
            && HasStoryItem("story_item_3");
    }

    public void ResetAll()
    {
        Coins = 0;
        GameCompleted = false;
        items.Clear();
        PlayerPrefs.DeleteKey("твой_ключ");
    }
    public bool TrySpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount) return false;
        Coins -= amount;
        return true;
    }
}