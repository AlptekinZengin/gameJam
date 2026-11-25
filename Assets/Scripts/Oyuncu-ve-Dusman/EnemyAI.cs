using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Hedef")]
    public Transform player;

    [Header("Hareket")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3f;

    [Header("Mesafe Ayarları")]
    public float detectRange = 4f;
    public float attackRange = 0.8f;

    [Header("Devriye Noktaları")]
    public Transform[] patrolPoints;

    [Header("Saldırı")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    private enum State { Idle, Patrol, Chase, Attack }
    private State currentState = State.Idle;

    private int currentPatrolIndex = 0;
    private float lastAttackTime = 0f;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 lastDir = Vector2.down;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        animator = GetComponent<Animator>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distToPlayer = Vector2.Distance(transform.position, player.position);

        if (distToPlayer <= attackRange)
            currentState = State.Attack;
        else if (distToPlayer <= detectRange)
            currentState = State.Chase;
        else if (patrolPoints != null && patrolPoints.Length > 0)
            currentState = State.Patrol;
        else
            currentState = State.Idle;

        switch (currentState)
        {
            case State.Idle:   DoIdle();   break;
            case State.Patrol: DoPatrol(); break;
            case State.Chase:  DoChase();  break;
            case State.Attack: DoAttack(); break;
        }
    }

    void SetAllAnimFalse()
    {
        animator.SetBool("Walk", false);
        animator.SetBool("Run", false);
        animator.SetBool("Attack", false);
        animator.SetBool("Stunned", false);
    }

    void DoIdle()
    {
        rb.linearVelocity = Vector2.zero;
        SetAllAnimFalse();
    }

    void DoPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || patrolPoints[currentPatrolIndex] == null)
        {
            DoIdle();
            return;
        }

        Transform target = patrolPoints[currentPatrolIndex];
        Vector2 dir = ((Vector2)target.position - (Vector2)transform.position).normalized;

        rb.linearVelocity = dir * patrolSpeed;
        SetDirection(dir);

        SetAllAnimFalse();
        animator.SetBool("Walk", true);

        if (Vector2.Distance(transform.position, target.position) < 0.2f)
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void DoChase()
    {
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * chaseSpeed;
        SetDirection(dir);

        SetAllAnimFalse();
        animator.SetBool("Run", true);
    }

    void DoAttack()
    {
        rb.linearVelocity = Vector2.zero;
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        SetDirection(dir);

        SetAllAnimFalse();
        animator.SetBool("Attack", true);

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage);
        }
    }

    void SetDirection(Vector2 dir)
    {
        if (dir.magnitude > 0.01f) lastDir = dir;
        animator.SetFloat("Horizontal", lastDir.x);
        animator.SetFloat("Vertical", lastDir.y);
    }

    public void TakeHit(float damage)
    {
        GetComponent<EnemyHealth>()?.TakeDamage(damage);
        StartCoroutine(StunnedAnim());
    }

    IEnumerator StunnedAnim()
    {
        SetAllAnimFalse();
        animator.SetBool("Stunned", true);
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("Stunned", false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}