using UnityEngine;

public class DefenseCard : MonoBehaviour
{
    public int defenseBonus = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // PlayerStats → PlayerHealth로 변경
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.AddDefense(defenseBonus); // ✅ PlayerHealth에 있는 함수
            }

            Destroy(gameObject); // 카드 제거
        }
    }
}
