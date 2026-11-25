using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public Slider healthSlider;
    public PlayerHealth playerHealth;

    [Header("Renkler")]
    public Image fillImage;
    public Color highColor = new Color(0.2f, 0.8f, 0.2f);   // Yeşil — dolu
    public Color midColor  = new Color(1f,   0.7f, 0f);      // Sarı — orta
    public Color lowColor  = new Color(0.9f, 0.1f, 0.1f);    // Kırmızı — az

    void Start()
    {
        // Player otomatik bul
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (healthSlider != null)
            healthSlider.maxValue = playerHealth.maxHealth;
    }

    void Update()
    {
        if (playerHealth == null || healthSlider == null) return;

        float current = playerHealth.GetCurrentHealth();
        healthSlider.value = current;

        // Renge göre renk değiştir
        if (fillImage != null)
        {
            float percent = current / playerHealth.maxHealth;
            if (percent > 0.5f)
                fillImage.color = highColor;
            else if (percent > 0.25f)
                fillImage.color = midColor;
            else
                fillImage.color = lowColor;
        }
    }
}