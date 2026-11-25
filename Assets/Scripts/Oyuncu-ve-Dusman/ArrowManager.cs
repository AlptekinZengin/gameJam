// // using UnityEngine;

// // public class ArrowManager : MonoBehaviour
// // {
// //     private float speed = 8f;
// //     private Vector2 moveDirection;
// //     public float timer = 1f;

// //     public void SetDirection(Vector2 dir)
// //     {
// //         moveDirection = dir.normalized;

// //         // Ok sprite'ı sağa baktığı varsayılır (0°)
// //         // Yön vektöründen açı hesapla ve döndür
// //         float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
// //         transform.rotation = Quaternion.Euler(0f, 0f, angle);
// //     }

// //     void Start()
// //     {
// //         Destroy(gameObject, timer);
// //     }

// //     void Update()
// //     {
// //         transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
// //     }
// // }using UnityEngine;

// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class ArrowManager : MonoBehaviour
// {
//     private float speed = 8f;
//     private Vector2 moveDirection;
//     public float timer = 1f;
//     public float spriteOffset = 0f; // ← Bu satır Inspector'da görünmeli

//     public void SetDirection(Vector2 dir)
//     {
//         moveDirection = dir.normalized;
//         float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
//         transform.rotation = Quaternion.Euler(0f, 0f, angle + spriteOffset);
//     }

//     void Start()
//     {
//         Destroy(gameObject, timer);
//     }

//     void Update()
//     {
//         transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
//     }
// }
using UnityEngine;

public class ArrowManager : MonoBehaviour
{
    private float speed = 8f;
    private Vector2 moveDirection;
    public float timer = 1f;
    public float spriteOffset = 180f;
    public float damage = 10f; // Ok hasarı

    public void SetDirection(Vector2 dir)
    {
        moveDirection = dir.normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + spriteOffset);
    }

    void Start()
    {
        Destroy(gameObject, timer);
    }

    void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Düşmana çarptı mı?
        EnemyAI enemy = other.GetComponent<EnemyAI>();
        if (enemy != null)
        {
            enemy.TakeHit(damage);
            Destroy(gameObject); // Ok yok olsun
        }
    }
}