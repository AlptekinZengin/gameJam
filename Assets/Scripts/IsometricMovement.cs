using UnityEngine;

public class IsometricMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    // İzometrik yön vektörleri (45° dönük grid için)
    private readonly Vector3 isoRight   = new Vector3(1f, 0f,  1f).normalized;
    private readonly Vector3 isoForward = new Vector3(-1f, 0f, 1f).normalized;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A/D veya ←/→
        float v = Input.GetAxisRaw("Vertical");   // W/S veya ↑/↓

        Vector3 moveDir = (isoRight * h + isoForward * v).normalized;
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // Sprite yönü (opsiyonel)
        if (moveDir != Vector3.zero)
        {
            FaceDirection(moveDir);
        }
    }

    void FaceDirection(Vector3 dir)
    {
        // Sağa gidiyorsa sprite'ı çevir
        if (dir.x + dir.z > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }
}