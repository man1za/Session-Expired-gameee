using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public Button loadButton;
    public TMP_Text messageText;
    public string firstLevelScene = "Level1";
    [SerializeField] private ComputerInteract computer;
    [SerializeField] private DoorToLevel door;

    void Start()
    {
        loadButton.interactable = SaveSystem.HasSave();
        if (messageText != null) messageText.text = "";
    }

    public void OnYes()
    {
        SaveSystem.Delete();
        if (StoryProgress.Instance != null) StoryProgress.Instance.ResetProgress();

        // The level is loaded only when the player walks through the door
        door.Unlock(firstLevelScene);
        computer.Close();
    }

    public void OnNo()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnLoadGame()
    {
        if (SaveSystem.TryLoad(out SaveData data)
            && !string.IsNullOrEmpty(data.sceneName)
            && Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            StoryProgress.Instance.ApplySaveData(data);
            SceneManager.LoadScene(data.sceneName);
        }
        else if (messageText != null)
        {
            messageText.text = "No valid save found";
        }
    }
}