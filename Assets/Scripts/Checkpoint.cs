// using UnityEngine;

// public class Checkpoint : MonoBehaviour
// {
//     private bool activated = false;
//     private SpriteRenderer sr;

//     [Header("Renkler")]
//     public Color inactiveColor = Color.gray;
//     public Color activeColor = Color.yellow;

//     void Start()
//     {
//         sr = GetComponent<SpriteRenderer>();
//         if (sr != null) sr.color = inactiveColor;
//     }

//     void OnTriggerEnter2D(Collider2D other)
//     {
//         if (activated) return;
//         if (!other.CompareTag("Player")) return;

//         activated = true;

//         // Renk değiştir
//         if (sr != null) sr.color = activeColor;

//         // Checkpoint'i kaydet
//         CheckpointManager.Instance?.SetCheckpoint(transform.position);

//         Debug.Log("Checkpoint aktif!");
//     }
// }
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;

        activated = true;
        CheckpointManager.Instance?.SetCheckpoint(transform.position);
        Debug.Log($"Checkpoint aktif: {gameObject.name}");
    }

    // Scene view'da görmek için (oyunda görünmez)
    void OnDrawGizmos()
{
    Gizmos.color = activated ? Color.green : Color.cyan;
    
    // BoxCollider2D yoksa varsayılan boyut kullan
    var col = GetComponent<BoxCollider2D>();
    Vector3 size = col != null ? (Vector3)col.size : Vector3.one * 3f;
    
    Gizmos.DrawWireCube(transform.position, size);
}}