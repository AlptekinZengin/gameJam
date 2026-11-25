// using UnityEngine;

// public class IsometricDepthSorter : MonoBehaviour
// {
//     private SpriteRenderer sr;
//     public float sortingOffset = 0f;

//     void Awake()
//     {
//         sr = GetComponent<SpriteRenderer>();
//     }

//     void LateUpdate()
//     {
//         // 2D izometrik: Y ekseni yüksekliği belirler
//         // Aşağıdaki objeler (düşük Y) önde görünür
//         sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 10) + (int)sortingOffset;
//     }
// }
using UnityEngine;

public class IsometricDepthSorter : MonoBehaviour
{
    private SpriteRenderer sr;

    [Tooltip("Objenin alt pivot noktası için offset")]
    public float sortingOffset = 0f;

    [Tooltip("İşaretle: bu obje hiç hareket etmiyor (performans için)")]
    public bool isStatic = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (isStatic) UpdateSorting(); // Sadece başta hesapla
    }

    void LateUpdate()
    {
        if (!isStatic) UpdateSorting();
    }

    void UpdateSorting()
    {
        if (sr == null) return;
        sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 10) + (int)sortingOffset;
    }
}