// using UnityEngine;
// using System.Collections;

// public class EnemyHealth : MonoBehaviour
// {
//     public float maxHealth = 100f;
//     private float currentHealth;
//     private bool isDead = false;

//     void Start()
//     {
//         currentHealth = maxHealth;
//     }

//     public void TakeDamage(float amount)
// {
//     if (isDead) return;

//     currentHealth -= amount;
//     currentHealth = Mathf.Max(currentHealth, 0f); // ← 0'ın altına düşmesin
//     Debug.Log($"Düşman hasar aldı: {amount} | Kalan can: {currentHealth}");

//     if (currentHealth <= 0f)
//     {
//         StartCoroutine(Die());
//     }
// }

//     IEnumerator Die()
//     {
//         if (isDead) yield break;
//         isDead = true;

//         // AI ve hareketi durdur
//         var ai = GetComponent<EnemyAI>();
//         if (ai != null) ai.enabled = false;

//         var rb = GetComponent<Rigidbody2D>();
//         if (rb != null) rb.linearVelocity = Vector2.zero;

//         // Ölüm animasyonu oynat
//         var anim = GetComponent<Animator>();
//         if (anim != null)
//         {
//             anim.SetBool("Walk", false);
//             anim.SetBool("Run", false);
//             anim.SetBool("Attack", false);
//             anim.SetBool("Death", true); // Animator'unda "Death" Bool varsa
//         }

//         // Animasyon bitince yok ol (2 saniye bekle)
//         yield return new WaitForSeconds(2f);
//         Destroy(gameObject);
//     }
// }
using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("Ok Dropu")]
    public GameObject arrowDropPrefab; // Inspector'dan ata
    public int arrowDropMin = 1;
    public int arrowDropMax = 2;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);
        Debug.Log($"Düşman hasar aldı: {amount} | Kalan can: {currentHealth}");

        if (currentHealth <= 0f)
            StartCoroutine(Die());
    }

    // IEnumerator Die()
    // {
    //     if (isDead) yield break;
    //     isDead = true;

    //     var ai = GetComponent<EnemyAI>();
    //     if (ai != null) ai.enabled = false;

    //     var rb = GetComponent<Rigidbody2D>();
    //     if (rb != null) rb.linearVelocity = Vector2.zero;

    //     var anim = GetComponent<Animator>();
    //     if (anim != null)
    //     {
    //         anim.SetBool("Walk", false);
    //         anim.SetBool("Run", false);
    //         anim.SetBool("Attack", false);
    //         anim.SetBool("Death", true);
    //     }

    //     // Ok düşür
    //     DropArrows();

    //     yield return new WaitForSeconds(2f);
    //     Destroy(gameObject);
    // }
    IEnumerator Die()
{
    if (isDead) yield break;
    isDead = true;

    var ai = GetComponent<EnemyAI>();
    if (ai != null) ai.enabled = false;

    var rb = GetComponent<Rigidbody2D>();
    if (rb != null) rb.linearVelocity = Vector2.zero;

    var anim = GetComponent<Animator>();
    if (anim != null)
    {
        anim.SetBool("Walk", false);
        anim.SetBool("Run", false);
        anim.SetBool("Attack", false);
        anim.SetBool("Death", true);
    }

    DropArrows();

    yield return new WaitForSeconds(2f);
    Destroy(gameObject); // ← sadece kendini yok eder
}

    void DropArrows()
    {
        if (arrowDropPrefab == null) return;

        int amount = Random.Range(arrowDropMin, arrowDropMax + 1);
        for (int i = 0; i < amount; i++)
        {
            // Biraz rastgele pozisyonda düşür
            Vector3 offset = new Vector3(
                Random.Range(-0.3f, 0.3f),
                Random.Range(-0.3f, 0.3f),
                0
            );
            Instantiate(arrowDropPrefab, transform.position + offset, Quaternion.identity);
        }
    }
}     