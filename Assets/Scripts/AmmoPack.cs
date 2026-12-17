using UnityEngine;

public class AmmoPack : MonoBehaviour
{
    public int bonusAmmo = 30;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShooter shooter = other.GetComponent<PlayerShooter>();
            if (shooter != null && shooter.gun != null)
            {
                shooter.gun.AddAmmo(bonusAmmo);
                Debug.Log($"총알 +{bonusAmmo} 보급됨! 현재 총알: {shooter.gun.ammoRemain}");
            }

            Destroy(gameObject); // 아이템 제거
        }
    }
}
