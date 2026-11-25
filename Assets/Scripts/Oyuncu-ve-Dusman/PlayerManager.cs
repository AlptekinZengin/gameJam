// // using System.Collections;
// // using System.Collections.Generic;
// // using UnityEngine;

// // public class PlayerManager : MonoBehaviour
// // {
// //     [Header("Noktalar")]
// //     public Transform ItenPoint;
// //     public Transform ShotPoint;

// //     [Header("Prefablar")]
// //     public GameObject ItemPrefab;
// //     public GameObject ThrowPrefab;
// //     public GameObject BowPrefab;

// //     [Header("Hareket")]
// //     public float moveSpeed = 3f;

// //     [Header("Saldırı")]
// //     public float attackDamage = 15f;
// //     public float attackRadius = 2f;
// //     public LayerMask enemyLayer;

// //     Rigidbody2D rb;
// //     Animator animator;
// //     private Vector2 lastMoveDir = Vector2.down;
// //     private Camera mainCam;

// //     void Start()
// //     {
// //         Application.targetFrameRate = 60;
// //         rb = GetComponent<Rigidbody2D>();
// //         animator = GetComponent<Animator>();
// //         rb.gravityScale = 0;
// //         mainCam = Camera.main;
// //     }

// //     void Update()
// //     {
// //         float x = Input.GetAxisRaw("Horizontal");
// //         float y = (x == 0) ? Input.GetAxisRaw("Vertical") : 0.0f;

// //         rb.linearVelocity = new Vector2(x, y).normalized * moveSpeed;

// //        if (x != 0 || y != 0)
// //         {
// //             animator.SetFloat("x", x);
// //             animator.SetFloat("y", y);
// //             animator.SetBool("Walk", true);
// //             lastMoveDir = new Vector2(x, y).normalized;
// //         }
// //         else
// //         {
// //             animator.SetBool("Walk", false);
// //         }

// //         HandleActions();
// //     }

// //    void HandleActions()
// // {
// //     // Slash — düşmana hasar verir
// //     if (Input.GetKeyDown(KeyCode.Z))
// //     {
// //         animator.SetTrigger("Slash");
// //         AttackEnemies();
// //     }

// //     if (Input.GetKeyDown(KeyCode.V)) animator.SetTrigger("Guard");
// //     if (Input.GetKeyDown(KeyCode.N)) animator.SetTrigger("Damage");

// //     // B — İksir kullan
// //     if (Input.GetKeyDown(KeyCode.B))
// //     {
// //         PlayerHealth ph = GetComponent<PlayerHealth>();

// //         if (ph != null && ph.HasPotion())
// //         {
// //             animator.SetTrigger("Item");
// //             ph.UsePotion();

// //             if (ItemPrefab != null && ItenPoint != null)
// //                 Instantiate(ItemPrefab, ItenPoint.position, transform.rotation);
// //         }
// //         else
// //         {
// //             Debug.Log("İksir yok!");
// //         }
// //     }

// //     if (Input.GetKeyDown(KeyCode.X)) StartCoroutine(ExecuteThrow());
// //     if (Input.GetMouseButtonDown(0)) StartCoroutine(ExecuteBow());
// //     if (Input.GetKeyDown(KeyCode.M)) animator.SetTrigger("Dead");
// // }
// //     void AttackEnemies()
// //     {
// //         Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayer);
// //         foreach (Collider2D hit in hits)
// //         {
// //             EnemyAI enemy = hit.GetComponent<EnemyAI>();
// //             if (enemy != null)
// //                 enemy.TakeHit(attackDamage);
// //         }
// //     }

// //     Vector2 GetMouseWorldDir()
// //     {
// //         Vector3 mouseScreen = Input.mousePosition;
// //         mouseScreen.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
// //         Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouseScreen);
// //         mouseWorld.z = transform.position.z;
// //         return (mouseWorld - transform.position).normalized;
// //     }

// //     IEnumerator ExecuteThrow()
// //     {
// //         animator.SetTrigger("Throw");
// //         yield return new WaitForSeconds(0.5f);
// //         if (ThrowPrefab != null)
// //             Instantiate(ThrowPrefab, ShotPoint.position, Quaternion.identity);
// //     }

// //     IEnumerator ExecuteBow()
// //     {
// //         Vector2 aimDir = GetMouseWorldDir();
// //         animator.SetFloat("x", aimDir.x);
// //         animator.SetFloat("y", aimDir.y);
// //         animator.SetTrigger("Bow");

// //         yield return new WaitForSeconds(0.6f);

// //         if (BowPrefab != null)
// //         {
// //             GameObject arrow = Instantiate(BowPrefab, ShotPoint.position, Quaternion.identity);
// //             ArrowManager arrowScript = arrow.GetComponent<ArrowManager>();
// //             if (arrowScript != null)
// //                 arrowScript.SetDirection(aimDir);
// //         }
// //     }

// //     void OnDrawGizmosSelected()
// //     {
// //         Gizmos.color = Color.blue;
// //         Gizmos.DrawWireSphere(transform.position, attackRadius);
// //     }
// // }
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class PlayerManager : MonoBehaviour
// {
//     [Header("Noktalar")]
//     public Transform ItenPoint;
//     public Transform ShotPoint;

//     [Header("Prefablar")]
//     public GameObject ItemPrefab;
//     public GameObject ThrowPrefab;
//     public GameObject BowPrefab;

//     [Header("Hareket")]
//     public float moveSpeed = 3f;

//     [Header("Saldırı")]
//     public float attackDamage = 15f;
//     public float attackRadius = 2f;
//     public LayerMask enemyLayer;

//     [Header("Ok Sistemi")]
//     public int maxArrows = 4;
//     private int currentArrows;

//     Rigidbody2D rb;
//     Animator animator;
//     private Vector2 lastMoveDir = Vector2.down;
//     private Camera mainCam;

//     void Start()
//     {
//         Application.targetFrameRate = 60;
//         rb = GetComponent<Rigidbody2D>();
//         animator = GetComponent<Animator>();
//         rb.gravityScale = 0;
//         mainCam = Camera.main;
//         currentArrows = maxArrows;
//     }

//     void Update()
//     {
//         float x = Input.GetAxisRaw("Horizontal");
//         float y = (x == 0) ? Input.GetAxisRaw("Vertical") : 0.0f;

//         rb.linearVelocity = new Vector2(x, y).normalized * moveSpeed;

//         if (x != 0 || y != 0)
//         {
//             animator.SetFloat("x", x);
//             animator.SetFloat("y", y);
//             animator.SetBool("Walk", true);
//             lastMoveDir = new Vector2(x, y).normalized;
//         }
//         else
//         {
//             animator.SetBool("Walk", false);
//         }

//         HandleActions();
//     }

//     void HandleActions()
//     {
//         if (Input.GetKeyDown(KeyCode.Z))
//         {
//             animator.SetTrigger("Slash");
//             AttackEnemies();
//         }

//         if (Input.GetKeyDown(KeyCode.V)) animator.SetTrigger("Guard");
//         if (Input.GetKeyDown(KeyCode.N)) animator.SetTrigger("Damage");

//         if (Input.GetKeyDown(KeyCode.B))
//         {
//             PlayerHealth ph = GetComponent<PlayerHealth>();
//             if (ph != null && ph.HasPotion())
//             {
//                 animator.SetTrigger("Item");
//                 ph.UsePotion();
//                 if (ItemPrefab != null && ItenPoint != null)
//                     Instantiate(ItemPrefab, ItenPoint.position, transform.rotation);
//             }
//             else
//             {
//                 Debug.Log("İksir yok!");
//             }
//         }

//         if (Input.GetKeyDown(KeyCode.X)) StartCoroutine(ExecuteThrow());
//         if (Input.GetMouseButtonDown(0)) StartCoroutine(ExecuteBow());
//         if (Input.GetKeyDown(KeyCode.M)) animator.SetTrigger("Dead");
//     }

//     void AttackEnemies()
//     {
//         Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayer);
//         foreach (Collider2D hit in hits)
//         {
//             EnemyAI enemy = hit.GetComponent<EnemyAI>();
//             if (enemy != null)
//                 enemy.TakeHit(attackDamage);
//         }
//     }

//     public void AddArrows(int amount)
//     {
//         currentArrows = Mathf.Min(currentArrows + amount, maxArrows);
//         Debug.Log($"Ok eklendi! Ok: {currentArrows}/{maxArrows}");
//     }

//     Vector2 GetMouseWorldDir()
//     {
//         Vector3 mouseScreen = Input.mousePosition;
//         mouseScreen.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
//         Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouseScreen);
//         mouseWorld.z = transform.position.z;
//         return (mouseWorld - transform.position).normalized;
//     }

//     IEnumerator ExecuteThrow()
//     {
//         animator.SetTrigger("Throw");
//         yield return new WaitForSeconds(0.5f);
//         if (ThrowPrefab != null)
//             Instantiate(ThrowPrefab, ShotPoint.position, Quaternion.identity);
//     }

//     IEnumerator ExecuteBow()
//     {
//         if (currentArrows <= 0)
//         {
//             Debug.Log("Ok bitti!");
//             yield break;
//         }

//         currentArrows--;
//         Debug.Log($"Ok: {currentArrows}/{maxArrows}");

//         Vector2 aimDir = GetMouseWorldDir();
//         animator.SetFloat("x", aimDir.x);
//         animator.SetFloat("y", aimDir.y);
//         animator.SetTrigger("Bow");

//         yield return new WaitForSeconds(0.6f);

//         if (BowPrefab != null)
//         {
//             GameObject arrow = Instantiate(BowPrefab, ShotPoint.position, Quaternion.identity);
//             ArrowManager arrowScript = arrow.GetComponent<ArrowManager>();
//             if (arrowScript != null)
//                 arrowScript.SetDirection(aimDir);
//         }
//     }

//     void OnDrawGizmosSelected()
//     {
//         Gizmos.color = Color.blue;
//         Gizmos.DrawWireSphere(transform.position, attackRadius);
//     }
// }
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Noktalar")]
    public Transform ItenPoint;
    public Transform ShotPoint;

    [Header("Prefablar")]
    public GameObject ItemPrefab;
    public GameObject ThrowPrefab;
    public GameObject BowPrefab;

    [Header("Hareket")]
    public float moveSpeed = 3f;

    [Header("Saldırı")]
    public float attackDamage = 15f;
    public float attackRadius = 2f;
    public LayerMask enemyLayer;

    [Header("Ok Sistemi")]
    public int maxArrows = 4;
    public int currentArrows;

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;

    private bool isDashing = false;
    private float dashCooldownTimer = 0f;

    Rigidbody2D rb;
    Animator animator;
    private Vector2 lastMoveDir = Vector2.down;
    private Camera mainCam;

    void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0;
        mainCam = Camera.main;
        currentArrows = maxArrows;
    }

    void Update()
    {
        // Cooldown sayacı
        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        // Dash sırasında her şeyi durdur
        if (isDashing) return;

        float x = Input.GetAxisRaw("Horizontal");
        float y = (x == 0) ? Input.GetAxisRaw("Vertical") : 0.0f;

        rb.linearVelocity = new Vector2(x, y).normalized * moveSpeed;

        if (x != 0 || y != 0)
        {
            animator.SetFloat("x", x);
            animator.SetFloat("y", y);
            animator.SetBool("Walk", true);
            lastMoveDir = new Vector2(x, y).normalized;
        }
        else
        {
            animator.SetBool("Walk", false);
        }

        HandleActions();
    }

    void HandleActions()
    {
        // Shift — Dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f)
        {
            StartCoroutine(Dash());
            return;
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            animator.SetTrigger("Slash");
            AttackEnemies();
        }

        if (Input.GetKeyDown(KeyCode.V)) animator.SetTrigger("Guard");
        if (Input.GetKeyDown(KeyCode.N)) animator.SetTrigger("Damage");

        if (Input.GetKeyDown(KeyCode.B))
        {
            PlayerHealth ph = GetComponent<PlayerHealth>();
            if (ph != null && ph.HasPotion())
            {
                animator.SetTrigger("Item");
                ph.UsePotion();
                if (ItemPrefab != null && ItenPoint != null)
                    Instantiate(ItemPrefab, ItenPoint.position, transform.rotation);
            }
            else
            {
                Debug.Log("İksir yok!");
            }
        }

        if (Input.GetKeyDown(KeyCode.X)) StartCoroutine(ExecuteThrow());
        if (Input.GetMouseButtonDown(0)) StartCoroutine(ExecuteBow());
        if (Input.GetKeyDown(KeyCode.M)) animator.SetTrigger("Dead");
    }

    IEnumerator Dash()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        Vector2 dashDir = lastMoveDir;
        if (dashDir == Vector2.zero) dashDir = Vector2.down;

        // Dash sırasında hasar almayı kapat (opsiyonel)
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        float timer = 0f;
        while (timer < dashDuration)
        {
            rb.linearVelocity = dashDir * dashSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        // Collider'ı geri aç
        if (col != null) col.enabled = true;

        isDashing = false;
        rb.linearVelocity = Vector2.zero;
    }

    void AttackEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayer);
        foreach (Collider2D hit in hits)
        {
            EnemyAI enemy = hit.GetComponent<EnemyAI>();
            if (enemy != null)
                enemy.TakeHit(attackDamage);
        }
    }

    public void AddArrows(int amount)
    {
        currentArrows = Mathf.Min(currentArrows + amount, maxArrows);
        Debug.Log($"Ok eklendi! Ok: {currentArrows}/{maxArrows}");
    }

    Vector2 GetMouseWorldDir()
    {
        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = transform.position.z;
        return (mouseWorld - transform.position).normalized;
    }

    IEnumerator ExecuteThrow()
    {
        animator.SetTrigger("Throw");
        yield return new WaitForSeconds(0.5f);
        if (ThrowPrefab != null)
            Instantiate(ThrowPrefab, ShotPoint.position, Quaternion.identity);
    }

    IEnumerator ExecuteBow()
    {
        if (currentArrows <= 0)
        {
            Debug.Log("Ok bitti!");
            yield break;
        }

        currentArrows--;
        Debug.Log($"Ok: {currentArrows}/{maxArrows}");

        Vector2 aimDir = GetMouseWorldDir();
        animator.SetFloat("x", aimDir.x);
        animator.SetFloat("y", aimDir.y);
        animator.SetTrigger("Bow");

        yield return new WaitForSeconds(0.6f);

        if (BowPrefab != null)
        {
            GameObject arrow = Instantiate(BowPrefab, ShotPoint.position, Quaternion.identity);
            ArrowManager arrowScript = arrow.GetComponent<ArrowManager>();
            if (arrowScript != null)
                arrowScript.SetDirection(aimDir);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}