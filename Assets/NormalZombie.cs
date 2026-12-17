using UnityEngine;
using UnityEngine.AI;

// 일반 좀비
[RequireComponent(typeof(Enemy))]
public class NormalEnemy : MonoBehaviour
{
    [SerializeField] private float healthMultiplier = 1.0f;
    [SerializeField] private float damageMultiplier = 1.0f;
    [SerializeField] private float runSpeedMultiplier = 1.0f;
    [SerializeField] private float patrolSpeedMultiplier = 1.0f;
    [SerializeField] private float scaleMultiplier = 1.0f;

    private void Awake()
    {
        StartCoroutine(InitAfterFrame());
    }

    private System.Collections.IEnumerator InitAfterFrame()
    {
        yield return null;

        Enemy enemy = GetComponent<Enemy>();
        var baseStats = EnemySpawner.lastBaseStats;

        float scaledHealth = baseStats.health * healthMultiplier;
        float scaledDamage = baseStats.damage * damageMultiplier;
        float scaledRunSpeed = baseStats.runSpeed * runSpeedMultiplier;
        float scaledPatrolSpeed = baseStats.patrolSpeed * patrolSpeedMultiplier;

        transform.localScale *= scaleMultiplier;

        enemy.Setup(
            health: scaledHealth,
            damage: scaledDamage,
            runSpeed: scaledRunSpeed,
            patrolSpeed: scaledPatrolSpeed,
            skinColor: enemy.GetComponentInChildren<Renderer>().material.color
        );

        enemy.attackRadius *= scaleMultiplier;
        enemy.viewDistance *= scaleMultiplier;

        AdjustNavMeshAndCollider(scaleMultiplier);
    }

    private void AdjustNavMeshAndCollider(float factor)
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.radius *= factor;
            agent.height *= factor;
        }

        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col != null)
        {
            col.radius *= factor;
            col.height *= factor;
        }
    }
}