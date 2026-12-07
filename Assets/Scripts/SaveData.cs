using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int coins;
    public List<string> storyItems = new List<string>();
    public string sceneName;
}