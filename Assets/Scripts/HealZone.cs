using UnityEngine;

public class HealZone : MonoBehaviour
{
    [Header("İyileşme Ayarları")]
    public float healPerSecond = 5f;  // Saniyede kaç can
    public float maxHealth = 100f;

    // private void OnTriggerStay2D(Collider2D other)
    // {
    //     if (!other.CompareTag("Player")) return;

    //     PlayerHealth ph = other.GetComponent<PlayerHealth>();
    //     if (ph == null) return;

    //     // Can doluysa iyileştirme
    //     if (ph.GetCurrentHealth() < maxHealth)
    //     {
    //         ph.Heal(healPerSecond * Time.deltaTime);
    //     }
    // }
    private void OnTriggerStay2D(Collider2D other)
{
    Debug.Log($"Stay içinde: {other.name}"); // ← ekle
    if (!other.CompareTag("Player")) return;

    PlayerHealth ph = other.GetComponent<PlayerHealth>();
    if (ph == null) return;

    if (ph.GetCurrentHealth() < maxHealth)
    {
        ph.Heal(healPerSecond * Time.deltaTime);
        Debug.Log($"İyileşiyor! Can: {ph.GetCurrentHealth()}"); // ← ekle
    }
}

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.8f, 0f, 0.8f, 0.3f);
        var col = GetComponent<Collider2D>();
        if (col != null)
            Gizmos.DrawCube(transform.position, col.bounds.size);
    }
    private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log($"Trigger'a giren: {other.name} - Tag: {other.tag}");
}
}