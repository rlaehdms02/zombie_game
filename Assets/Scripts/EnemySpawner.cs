using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EpicEnemyEntry
{
    public Enemy prefab;
    [Min(0)] public int count;
}

[System.Serializable]
public class WaveData
{
    [Min(0)] public int normalCount = 5;
    public Enemy normalEnemyPrefab;
    public List<EpicEnemyEntry> epicEnemies;
}

public class EnemyStats
{
    public float health;
    public float damage;
    public float runSpeed;
    public float patrolSpeed;
    public Color skinColor;

    public EnemyStats(float h, float d, float s, float p, Color c)
    {
        health = h;
        damage = d;
        runSpeed = s;
        patrolSpeed = p;
        skinColor = c;
    }
}

public class EnemySpawner : MonoBehaviour
{
    private readonly List<Enemy> enemies = new List<Enemy>();
    public static EnemyStats lastBaseStats;

    [Header("기본 프리팹 (없을 경우 대체)")]
    public Enemy defaultEnemyPrefab;

    [Header("스폰 지점")]
    public Transform[] spawnPoints;

    [Header("웨이브 설정")]
    public List<WaveData> waveSettings = new List<WaveData>();

    [Header("기본 능력치")]
    public float baseHealth = 20f;
    public float baseDamage = 2f;
    public float baseSpeed = 1f;

    [Header("웨이브별 증가량")]
    public float healthGrowth = 10f;
    public float damageGrowth = 2f;
    public float speedGrowth = 1.2f;
    public float maxSpeed = 8f;

    public Color strongEnemyColor = Color.red;

    private int wave;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameover) return;
        if (enemies.Count <= 0) SpawnWave();
        UpdateUI();
    }

    private void UpdateUI()
    {
        UIManager.Instance.UpdateWaveText(wave, enemies.Count);
    }

    private void SpawnWave()
    {
        wave++;
        Debug.Log($"[Wave {wave}] Spawn 시작");

        if (wave - 1 >= waveSettings.Count)
        {
            Debug.LogWarning("[EnemySpawner] 웨이브 설정이 없음");
            return;
        }

        WaveData setting = waveSettings[wave - 1];
        int normalCount = setting.normalCount;
        Enemy normalPrefab = setting.normalEnemyPrefab != null ? setting.normalEnemyPrefab : defaultEnemyPrefab;

        // ✅ 기본 능력치 계산
        float health = baseHealth + wave * healthGrowth;
        float damage = baseDamage + wave * damageGrowth;
        float runSpeed = Mathf.Min(baseSpeed + wave * speedGrowth, maxSpeed);
        float patrolSpeed = runSpeed * 0.3f;
        Color skinColor = Color.Lerp(Color.white, strongEnemyColor, Mathf.InverseLerp(baseSpeed, maxSpeed, runSpeed));
        lastBaseStats = new EnemyStats(health, damage, runSpeed, patrolSpeed, skinColor);

        // ✅ 기본 좀비 생성
        for (int i = 0; i < normalCount; i++)
        {
            CreateEnemy(normalPrefab, lastBaseStats);
        }

        // ✅ 에픽 좀비 생성
        if (setting.epicEnemies != null)
        {
            foreach (var epic in setting.epicEnemies)
            {
                for (int i = 0; i < epic.count; i++)
                {
                    CreateEnemy(epic.prefab, lastBaseStats);  // Fast/Tank는 자체 조정함
                    Debug.Log($"[EnemySpawner] 에픽 좀비 생성됨: {epic.prefab.name}");
                }
            }
        }
    }

    private void CreateEnemy(Enemy prefab, EnemyStats stats)
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Enemy enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        enemy.Setup(stats.health, stats.damage, stats.runSpeed, stats.patrolSpeed, stats.skinColor);

        enemies.Add(enemy);
        enemy.OnDeath += () => enemies.Remove(enemy);
        enemy.OnDeath += () => Destroy(enemy.gameObject, 10f);
        enemy.OnDeath += () => GameManager.Instance.AddScore(100);

        Debug.Log($"[EnemySpawner] 기본 좀비 생성됨 | 체력: {stats.health}, 공격력: {stats.damage}, 속도: {stats.runSpeed}");
    }
}
