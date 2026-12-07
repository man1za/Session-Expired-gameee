using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorToLevel : MonoBehaviour
{
    [SerializeField] private GameObject doorModel;

    private bool unlocked;
    private string levelSceneName;

    public void Unlock(string sceneName)
    {
        levelSceneName = sceneName;
        unlocked = true;
        if (doorModel != null) doorModel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!unlocked || !other.CompareTag("Player")) return;
        if (!Application.CanStreamedLevelBeLoaded(levelSceneName)) return;
        SceneManager.LoadScene(levelSceneName);
    }
}