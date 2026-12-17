using UnityEngine;

public class AttackCard : MonoBehaviour
{
    public float bonusAttack = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth stats = other.GetComponent<PlayerHealth>();
            if (stats != null)
            {
                stats.AddAttackPower(bonusAttack); // PlayerHealth 내부 함수 호출
            }

            Destroy(gameObject); // 아이템 제거
        }
    }
}
