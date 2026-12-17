using UnityEngine;

public class ReloadCard : MonoBehaviour
{
    public float reloadReduction = 0.3f;  // 줄어들 시간
    public float minReloadTime = 0.5f;    // 최소 장전 시간
    public int scoreBonus = 100;          // 점수 보너스

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("🔔 트리거 진입: " + other.name); // ✅ 충돌 로그 찍힘?

        if (other.CompareTag("Player"))
        {
            Debug.Log("🎯 Player 태그 감지됨");

            var shooter = other.GetComponent<PlayerShooter>();
            if (shooter == null)
            {
                Debug.LogWarning("❌ PlayerShooter 없음");
                return;
            }

            if (shooter.gun == null)
            {
                Debug.LogWarning("❌ Gun이 연결되지 않음");
                return;
            }

            Gun gun = shooter.gun;

            if (gun.reloadTime > minReloadTime)
            {
                gun.reloadTime = Mathf.Max(gun.reloadTime - reloadReduction, minReloadTime);
                Debug.Log($"✅ 장전 시간 감소됨: {gun.reloadTime:0.00}초");
            }
            else
            {
                GameManager.Instance.AddScore(scoreBonus);
                Debug.Log($"🎉 최소 장전 시간 도달 → 점수 +{scoreBonus}");
            }

            Destroy(gameObject);
        }
    }
}
