using UnityEngine;
using UnityEngine.AI;

// 체력 위주의 느린 좀비
public class TankEnemy : MonoBehaviour
{
    [SerializeField] private float healthMultiplier = 2.0f;
    [SerializeField] private float damageMultiplier = 1.2f;
    [SerializeField] private float runSpeedMultiplier = 0.8f;
    [SerializeField] private float patrolSpeedMultiplier = 2f / 3f;
    [SerializeField] private float scaleMultiplier = 1.5f;

    private void Awake()
    {
        StartCoroutine(InitAfterFrame());
    }

    private System.Collections.IEnumerator InitAfterFrame()
    {
        yield return null;

        Enemy enemy = GetComponent<Enemy>();
        if (EnemySpawner.lastBaseStats == null)
        {
            Debug.LogWarning("[TankEnemy] EnemySpawner.lastBaseStats가 null입니다. 기본값을 찾을 수 없습니다.");
            yield break;
        }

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
        var agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.radius *= factor;
            agent.height *= factor;
        }

        var col = GetComponent<CapsuleCollider>();
        if (col != null)
        {
            col.radius *= factor;
            col.height *= factor;
        }
    }
}
