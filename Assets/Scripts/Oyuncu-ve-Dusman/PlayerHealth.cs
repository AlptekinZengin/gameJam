// using UnityEngine;

// public class PlayerHealth : MonoBehaviour
// {
//     [Header("Can")]
//     public float maxHealth = 100f;
//     private float currentHealth;
//     private bool isDead = false;

//     [Header("Kalkan")]
//     public float blockDamageMultiplier = 0.2f;
//     private bool isBlocking = false;

//     [Header("İksir")]
//     [Range(0f, 1f)]
//     public float potionHealPercent = 0.5f; // %50
//     private bool potionUsed = false; // Tek kullanım

//     void Start()
//     {
//         currentHealth = maxHealth;
//     }

//     void Update()
//     {
//         if (isDead) return;
//         isBlocking = Input.GetKey(KeyCode.V);
//     }

//     public void TakeDamage(float amount)
//     {
//         if (isDead) return;

//         float finalDamage = isBlocking ? amount * blockDamageMultiplier : amount;
//         currentHealth -= finalDamage;

//         if (isBlocking)
//             Debug.Log($"Kalkanla hasar alındı: {finalDamage} (orijinal: {amount})");
//         else
//             Debug.Log($"Hasar alındı: {finalDamage}");

//         if (currentHealth <= 0f)
//         {
//             currentHealth = 0f;
//             Die();
//         }
//     }

//     // İksir kullan
//     public bool UsePotion()
//     {
//         if (potionUsed)
//         {
//             Debug.Log("İksir zaten kullanıldı!");
//             return false;
//         }

//         if (currentHealth >= maxHealth)
//         {
//             Debug.Log("Can zaten dolu!");
//             return false;
//         }

//         float healAmount = maxHealth * potionHealPercent;
//         currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
//         potionUsed = true;

//         Debug.Log($"İksir kullanıldı! +{healAmount} can. Mevcut can: {currentHealth}");
//         return true;
//     }

//     public bool HasPotion() => !potionUsed;

//     void Die()
//     {
//         if (isDead) return;
//         isDead = true;

//         var rb = GetComponent<Rigidbody2D>();
//         if (rb != null)
//         {
//             rb.linearVelocity = Vector2.zero;
//             rb.bodyType = RigidbodyType2D.Static;
//         }

//         var anim = GetComponent<Animator>();
//         if (anim != null)
//         {
//             anim.SetBool("Walk", false);
//             anim.SetBool("Run", false);
//             anim.SetTrigger("Dead");
//         }

//         var pm = GetComponent<PlayerManager>();
//         if (pm != null) pm.enabled = false;

//         var col = GetComponent<Collider2D>();
//         if (col != null) col.enabled = false;

//         Debug.Log("Player öldü!");
//     }

//     public float GetHealthPercent() => currentHealth / maxHealth;
//     public float GetCurrentHealth() => currentHealth;
// }
using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Can")]
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("Kalkan")]
    public float blockDamageMultiplier = 0.2f;
    private bool isBlocking = false;

    [Header("İksir")]
    [Range(0f, 1f)]
    public float potionHealPercent = 0.5f;
    private bool potionUsed = false;

    [Header("Hak Sistemi")]
    public int maxLives = 3;
    private int currentLives;

    [Header("Yeniden Doğma")]
    public float respawnDelay = 2f; // Kaç saniye sonra canlanır

    void Start()
    {
        currentHealth = maxHealth;
        currentLives = maxLives;
        Debug.Log($"Haklar: {currentLives}/{maxLives}");
    }

    void Update()
    {
        if (isDead) return;
        isBlocking = Input.GetKey(KeyCode.V);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        float finalDamage = isBlocking ? amount * blockDamageMultiplier : amount;
        currentHealth -= finalDamage;

        if (isBlocking)
            Debug.Log($"Kalkanla hasar alındı: {finalDamage} (orijinal: {amount})");
        else
            Debug.Log($"Hasar alındı: {finalDamage}");

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }
    public void Heal(float amount)
{
    if (isDead) return;
    currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
}

    public bool UsePotion()
    {
        if (potionUsed) { Debug.Log("İksir zaten kullanıldı!"); return false; }
        if (currentHealth >= maxHealth) { Debug.Log("Can zaten dolu!"); return false; }

        float healAmount = maxHealth * potionHealPercent;
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        potionUsed = true;
        Debug.Log($"İksir kullanıldı! +{healAmount} can.");
        return true;
    }

    public bool HasPotion() => !potionUsed;

  void Die()
{
    if (isDead) return;
    isDead = true;

    currentLives--;
    Debug.Log($"Öldü! Kalan hak: {currentLives}/{maxLives}");

    var rb = GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
    }

    var anim = GetComponent<Animator>();
    if (anim != null)
    {
        anim.SetBool("Walk", false);
        // "Run" satırı kaldırıldı
        anim.SetTrigger("Dead");
    }

    var pm = GetComponent<PlayerManager>();
    if (pm != null) pm.enabled = false;

    var col = GetComponent<Collider2D>();
    if (col != null) col.enabled = false;

    if (currentLives > 0)
        StartCoroutine(Respawn());
    else
        StartCoroutine(GameOver());
}

   IEnumerator Respawn()
{
    yield return new WaitForSeconds(respawnDelay);

    Vector3 spawnPos = CheckpointManager.Instance != null
        ? CheckpointManager.Instance.GetCheckpointPos()
        : Vector3.zero;

    transform.position = spawnPos;

    isDead = false;
    currentHealth = maxHealth;
    potionUsed = false;

    var rb = GetComponent<Rigidbody2D>();
    if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;

    var col = GetComponent<Collider2D>();
    if (col != null) col.enabled = true;

    var pm = GetComponent<PlayerManager>();
    if (pm != null) pm.enabled = true;

    var anim = GetComponent<Animator>();
    if (anim != null)
    {
        anim.SetBool("Walk", false);
        anim.Play("Stay"); // ← Idle animasyonuna dön
    }

    Debug.Log($"Yeniden doğdu! Kalan hak: {currentLives}/{maxLives}");
}

    IEnumerator GameOver()
    {
        yield return new WaitForSeconds(respawnDelay);
        Debug.Log("GAME OVER — Tüm haklar bitti!");
        
        // Sahneyi yeniden yükle
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public float GetHealthPercent() => currentHealth / maxHealth;
    public float GetCurrentHealth() => currentHealth;
    public int GetCurrentLives() => currentLives;
}