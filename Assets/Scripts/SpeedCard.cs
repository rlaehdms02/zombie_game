using UnityEngine;

public class SpeedCard : MonoBehaviour
{
    public float speedBonus = 2f;  // 추가할 이동속도

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.speed += speedBonus;
                Debug.Log($" 이동속도 증가! 현재 속도: {movement.speed}");
            }

            Destroy(gameObject);
        }
    }
}
