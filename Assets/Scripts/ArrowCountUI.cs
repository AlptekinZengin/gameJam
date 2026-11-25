using UnityEngine;
using TMPro;

public class ArrowCountUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public TextMeshProUGUI arrowText;
    public PlayerManager playerManager;

    void Start()
    {
        if (playerManager == null)
            playerManager = FindFirstObjectByType<PlayerManager>();

        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerManager == null || arrowText == null) return;
        arrowText.text = "Ok: " + playerManager.currentArrows + "/" + playerManager.maxArrows;
        // arrowText.text = $ {playerManager.currentArrows}/{playerManager.maxArrows}";
    }
}