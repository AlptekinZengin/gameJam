using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public TextMeshProUGUI livesText;
    public PlayerHealth playerHealth;

    void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerHealth == null || livesText == null) return;

        // Kalp sembolü yerine metin
        string display = "";
        for (int i = 0; i < playerHealth.GetCurrentLives(); i++)
            display += "* ";

        livesText.text = "Can: " + display;
    }
}