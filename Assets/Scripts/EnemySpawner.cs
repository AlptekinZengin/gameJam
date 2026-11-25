using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Düşman")]
    public GameObject enemyPrefab;
    public int spawnCount = 3;

    [Header("Spawn Alanı")]
    public float spawnRadius = 5f;

    [Header("Patrol Noktaları")]
    public Transform[] patrolPoints;

    void Start()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            // Rastgele pozisyonda spawn et
            Vector2 randomPos = (Vector2)transform.position + 
                                Random.insideUnitCircle * spawnRadius;

            GameObject enemy = Instantiate(
                enemyPrefab,
                new Vector3(randomPos.x, randomPos.y, 0),
                Quaternion.identity
            );

            // Patrol noktalarını ata
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            if (ai != null && patrolPoints.Length > 0)
                ai.patrolPoints = patrolPoints;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}