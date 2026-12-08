using UnityEngine;

public class ShopNpc : MonoBehaviour
{
    [SerializeField] private ShopUI shop;
    [SerializeField] private GameObject hint; // надпись "Press E", можно оставить пустым

    private bool playerNear;

    private void Start()
    {
        if (hint != null) hint.SetActive(false);
    }

    private void Update()
    {
        if (playerNear && !shop.IsOpen && Input.GetKeyDown(KeyCode.E))
        {
            shop.Open();
            if (hint != null) hint.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = true;
        if (hint != null && !shop.IsOpen) hint.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        if (hint != null) hint.SetActive(false);
    }
}