using System;
using System.Collections.Generic;
using UnityEngine;

public static class SaveSystem
{
    private const string Key = "SessionExpired_Save";

    public static bool HasSave()
    {
        return PlayerPrefs.HasKey(Key);
    }

    public static void Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save failed: " + e.Message);
        }
    }

    public static bool TryLoad(out SaveData data)
    {
        data = null;
        if (!HasSave()) return false;

        try
        {
            data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Save is corrupted: " + e.Message);
            return false;
        }

        if (data == null) return false;

        // validation of bad data
        if (data.coins < 0) data.coins = 0;
        if (data.storyItems == null) data.storyItems = new List<string>();
        if (string.IsNullOrEmpty(data.sceneName) ||
            !Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            return false;
        }

        return true;
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey("SaveData");
        PlayerPrefs.Save();
    }
}