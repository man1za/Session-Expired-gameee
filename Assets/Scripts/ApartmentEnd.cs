using UnityEngine;
using UnityEngine.SceneManagement;

public class ApartmentEnd : MonoBehaviour
{
    [SerializeField] private GameObject endPanel;
    [SerializeField] private MonoBehaviour[] disableOnEnd;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        endPanel.SetActive(true);
        foreach (var script in disableOnEnd)
            if (script != null) script.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void BackToMenu()
    {
        if (StoryProgress.Instance != null) StoryProgress.Instance.ResetAll();
        SceneManager.LoadScene("StartMenu");
    }
}