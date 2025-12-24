using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;

    [Header("Attack Settings")]
    public int damage = 10;
    public float attackSpeed = 1.0f; // Jak často útočí (vteřiny)
    private float nextAttackTime = 0;
    public float attackRange = 1.5f; // Vzdálenost, na kterou sněhulák útočí

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        // Pokud jsme hráče nepřiřadili v Inspectoru, zkusíme ho najít podle Tagu
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Kontrola chyb
        if (agent == null) Debug.LogError("Snehulak nema komponentu NavMeshAgent na objektu: " + gameObject.name);
        if (player == null) Debug.LogError("Snehulak nenasel objekt s tagem Player!");
    }

    void Update()
    {
        if (player == null || agent == null) return;

        // 1. POHYB: Pokud je agent na NavMeshi, pronásleduj hráče
        if (agent.isOnNavMesh)
        {
            agent.SetDestination(player.position);
            Debug.DrawLine(transform.position, player.position, Color.red);
        }
        else
        {
            Debug.LogWarning(gameObject.name + " neni na NavMeshi!");
        }

        // 2. ÚTOK: Kontrola vzdálenosti pro útok
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackSpeed;
            }
        }
    }

    void Attack()
    {
        // Zkusíme najít skript PlayerHealth na objektu hráče
        PlayerHealth healthScript = player.GetComponent<PlayerHealth>();

        if (healthScript != null)
        {
            healthScript.TakeDamage(damage);
            Debug.Log("Snehulák zaútočil! Hráč dostal ránu za: " + damage);
        }
        else
        {
            Debug.LogWarning("Snehulak utoci, ale Hrac nema skript 'PlayerHealth'!");
        }
    }
}