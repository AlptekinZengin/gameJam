using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;
    
    [Header("Başlangıç Pozisyonu")]
    public Transform startPoint;
    
    private Vector3 lastCheckpointPos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Başlangıç noktasını checkpoint olarak kaydet
        if (startPoint != null)
            lastCheckpointPos = startPoint.position;
        else
            // lastCheckpointPos = FindObjectOfType<PlayerManager>().transform.position;
            lastCheckpointPos = FindFirstObjectByType<PlayerManager>().transform.position;
    }

    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpointPos = position;
        Debug.Log($"Checkpoint kaydedildi: {position}");
    }

    public Vector3 GetCheckpointPos() => lastCheckpointPos;
}