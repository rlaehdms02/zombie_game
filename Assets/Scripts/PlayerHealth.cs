using UnityEngine;

public class PlayerHealth : LivingEntity
{
    private Animator animator;
    private AudioSource playerAudioPlayer;

    public AudioClip deathClip;
    public AudioClip hitClip;

    public int defenseAmount = 0;
    public float attackPower = 25f;

    private void Awake()
    {
        playerAudioPlayer = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();

        defenseAmount = GameManager.Instance.LoadDefense();
        attackPower = GameManager.Instance.LoadAttack();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        UpdateUI();
    }

    public override void RestoreHealth(float newHealth)
    {
        base.RestoreHealth(newHealth);
        UpdateUI();
    }

    private void UpdateUI()
    {
        UIManager.Instance.UpdateHealthText(dead ? 0f : health);
    }

    public override bool ApplyDamage(DamageMessage damageMessage)
    {
        float finalDamage = Mathf.Max(damageMessage.amount - defenseAmount, 0f);
        damageMessage.amount = finalDamage;

        if (!base.ApplyDamage(damageMessage)) return false;

        EffectManager.Instance.PlayHitEffect(damageMessage.hitPoint, damageMessage.hitNormal, transform, EffectManager.EffectType.Flesh);
        playerAudioPlayer.PlayOneShot(hitClip);
        UpdateUI();

        return true;
    }

    public void AddDefense(int amount)
    {
        defenseAmount += amount;
        GameManager.Instance.SaveDefense(defenseAmount);
        Debug.Log($"방어력 증가! 현재 방어력: {defenseAmount}");
    }

    public void AddAttackPower(float amount)
    {
        attackPower += amount;
        GameManager.Instance.SaveAttack(attackPower);
        Debug.Log($"공격력 증가! 현재 공격력: {attackPower}");
    }

    public override void Die()
    {
        base.Die();

        playerAudioPlayer.PlayOneShot(deathClip);
        animator.SetTrigger("Die");
        UpdateUI();

        Invoke(nameof(Respawn), 3f);
    }

    private void Respawn()
    {
        RestoreHealth(startingHealth);
        dead = false;

        animator.Rebind();
        animator.Update(0f);
        transform.position = Vector3.zero;

        UpdateUI();
    }
}
