using UnityEngine;

public class ArrowDrop : MonoBehaviour
{
    public int arrowAmount = 1; // Kaç ok versin

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerManager pm = other.GetComponent<PlayerManager>();
        if (pm != null)
        {
            pm.AddArrows(arrowAmount);
            Destroy(gameObject);
        }
    }
}