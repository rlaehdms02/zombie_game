using UnityEngine;
using UnityEngine.AI;

public class FastEnemy : MonoBehaviour
{
    [SerializeField] private float healthMultiplier = 0.8f;
    [SerializeField] private float damageMultiplier = 1.0f;
    [SerializeField] private float runSpeedMultiplier = 1.5f;
    [SerializeField] private float patrolSpeedMultiplier = 1.5f;
    [SerializeField] private float scaleMultiplier = 0.8f;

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
            Debug.LogWarning("[FastEnemy] EnemySpawner.lastBaseStats가 null입니다. 기본값으로 초기화됨.");
            yield break;
        }

        var baseStats = EnemySpawner.lastBaseStats;

        float scaledHealth = baseStats.health * healthMultiplier;
        float scaledDamage = baseStats.damage * damageMultiplier;
        float scaledRunSpeed = baseStats.runSpeed * runSpeedMultiplier;
        float scaledPatrolSpeed = baseStats.patrolSpeed * patrolSpeedMultiplier;

        // 크기 축소
        transform.localScale *= scaleMultiplier;

        // 능력치 설정
        enemy.Setup(scaledHealth, scaledDamage, scaledRunSpeed, scaledPatrolSpeed,
            enemy.GetComponentInChildren<Renderer>().material.color);

        // 범위 축소
        enemy.attackRadius *= scaleMultiplier;
        enemy.viewDistance *= scaleMultiplier;

        // 네브메시/콜라이더 축소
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
