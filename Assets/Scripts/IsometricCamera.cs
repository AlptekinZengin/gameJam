using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [Header("Takip Hedefi")]
    public Transform target;

    [Header("Kamera Ayarları")]
   public Vector3 offset = new Vector3(0f, 0f, -10f); // Y = 0 olsun
    public float smoothSpeed = 8f;

    [Header("Zoom Ayarları")]
    public float zoomSpeed = 1f;
    public float minZoom = 2f;
    public float maxZoom = 6f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographicSize = 2f; // 4'ten 2'ye düşür, daha yakın
    }

    void LateUpdate()
    {
        if (target == null) return;
        FollowTarget();
        HandleZoom();
    }

    void FollowTarget()
    {
        // Sadece X ve Y takip et, Z sabit kalsın (-10)
        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            offset.z  // Z'yi asla değiştirme
        );

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        cam.orthographicSize -= scroll * zoomSpeed;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
    }
}