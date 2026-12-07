using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPopup : MonoBehaviour
{
    public static ItemPopup Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float showTime = 3f;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(string message, Sprite sprite)
    {
        StopAllCoroutines();
        text.text = message;
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        panel.SetActive(true);
        StartCoroutine(HideLater());
    }

    private IEnumerator HideLater()
    {
        yield return new WaitForSeconds(showTime);
        panel.SetActive(false);
    }
}