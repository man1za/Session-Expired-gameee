using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public Button loadButton;
    public TMP_Text messageText;
    public string firstLevelScene = "Level1";

    void Start()
    {
        // make sure the mouse is usable in the menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        loadButton.interactable = SaveSystem.HasSave();
        if (messageText != null) messageText.text = "";
    }

    public void OnYes()
    {
        SaveSystem.Delete();
        StoryProgress.Instance.ResetProgress();
        SceneManager.LoadScene(firstLevelScene);
    }

    public void OnNo()
    {
        Application.Quit();
    }

    public void OnLoadGame()
    {
        if (SaveSystem.TryLoad(out SaveData data))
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