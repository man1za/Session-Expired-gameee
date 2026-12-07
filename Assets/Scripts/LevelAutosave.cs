using UnityEngine;

public class LevelAutosave : MonoBehaviour
{
    void Start()
    {
        if (StoryProgress.Instance != null)
            StoryProgress.Instance.SaveGame();
    }
}