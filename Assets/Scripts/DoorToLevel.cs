using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorToLevel : MonoBehaviour
{
    [SerializeField] private GameObject doorModel;

    private bool unlocked;
    private string levelSceneName;

    // НОВОЕ: после хорошей концовки дверь открыта сама и ведёт в квартиру
    private void Start()
    {
        if (StoryProgress.Instance != null && StoryProgress.Instance.GameCompleted)
            Unlock("Apartment");
    }

    public void Unlock(string sceneName)
    {
        levelSceneName = sceneName;
        unlocked = true;
        if (doorModel != null) doorModel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!unlocked || !other.CompareTag("Player")) return;

        // НОВОЕ: если игра пройдена, всегда идём в квартиру
        string target = levelSceneName;
        if (StoryProgress.Instance != null && StoryProgress.Instance.GameCompleted)
            target = "Apartment";

        if (!Application.CanStreamedLevelBeLoaded(target)) return;
        SceneManager.LoadScene(target);
    }
}