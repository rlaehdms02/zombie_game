using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class Enemy : LivingEntity
{
    private enum State { Patrol, Tracking, AttackBegin, Attacking }
    private State state;

    private NavMeshAgent agent;
    private Animator animator;

    public Transform attackRoot;
    public Transform eyeTransform;

    private AudioSource audioPlayer;
    public AudioClip hitClip;
    public AudioClip deathClip;

    private Renderer skinRenderer;

    [Range(0.01f, 2f)] public float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    public float attackRadius = 2f;
    private float attackDistance;

    public float fieldOfView = 360f;
    public float viewDistance = 40f;

    // ✅ 인스펙터에서 확인 가능하도록 공개
    public float runSpeed;
    public float patrolSpeed;
    public float damage;

    public LivingEntity targetEntity;
    public LayerMask whatIsTarget;

    private RaycastHit[] hits = new RaycastHit[10];
    private List<LivingEntity> lastAttackedTargets = new List<LivingEntity>();
    private bool hasTarget => targetEntity != null && !targetEntity.dead;

    [Header("Card Drop Settings")]
    [Range(0f, 1f)] public float cardDropChance = 0.3f;

    [System.Serializable]
    public struct DropCard
    {
        public GameObject prefab;
        [Range(0f, 1f)] public float weight;
    }

    public List<DropCard> dropCards = new List<DropCard>();

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (attackRoot != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
            Gizmos.DrawSphere(attackRoot.position, attackRadius);
        }

        if (eyeTransform != null)
        {
            var halfFOV = fieldOfView * 0.5f;
            var leftDir = Quaternion.AngleAxis(-halfFOV, Vector3.up) * transform.forward;
            Handles.color = new Color(1f, 1f, 1f, 0.2f);
            Handles.DrawSolidArc(eyeTransform.position, Vector3.up, leftDir, fieldOfView, viewDistance);
        }
    }
#endif

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioPlayer = GetComponent<AudioSource>();
        skinRenderer = GetComponentInChildren<Renderer>();

        attackDistance = Vector3.Distance(
            transform.position,
            new Vector3(attackRoot.position.x, transform.position.y, attackRoot.position.z)
        ) + attackRadius + agent.radius;

        agent.stoppingDistance = attackDistance;
        animator.applyRootMotion = false;
    }

    public void Setup(float health, float damage, float runSpeed, float patrolSpeed, Color skinColor)
    {
        this.startingHealth = health;
        this.health = health;
        this.damage = damage;
        this.runSpeed = runSpeed;
        this.patrolSpeed = patrolSpeed;
        skinRenderer.material.color = skinColor;

        Debug.Log($"[Enemy.Setup] 적용된 값 → 체력: {health}, 공격력: {damage}, 속도: {runSpeed}");
    }

    private void Start()
    {
        StartCoroutine(UpdatePath());
    }

    private void Update()
    {
        if (dead) return;

        if (state == State.Tracking && hasTarget &&
            Vector3.Distance(targetEntity.transform.position, transform.position) <= attackDistance)
        {
            BeginAttack();
        }

        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    private void FixedUpdate()
    {
        if (dead) return;

        if ((state == State.AttackBegin || state == State.Attacking) && hasTarget)
        {
            Vector3 dir = targetEntity.transform.position - transform.position;
            Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
            float targetY = lookRot.eulerAngles.y;

            transform.eulerAngles = Vector3.up * Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetY,
                ref turnSmoothVelocity,
                turnSmoothTime
            );
        }

        if (state == State.Attacking && hasTarget)
        {
            float delta = agent.velocity.magnitude * Time.deltaTime;
            int size = Physics.SphereCastNonAlloc(
                attackRoot.position,
                attackRadius,
                transform.forward,
                hits,
                delta,
                whatIsTarget
            );

            for (int i = 0; i < size; i++)
            {
                var attackTargetEntity = hits[i].collider.GetComponent<LivingEntity>();
                if (attackTargetEntity != null && !lastAttackedTargets.Contains(attackTargetEntity))
                {
                    var msg = new DamageMessage
                    {
                        amount = damage,
                        damager = gameObject,
                        hitPoint = attackRoot.TransformPoint(hits[i].point),
                        hitNormal = attackRoot.TransformDirection(hits[i].normal)
                    };

                    attackTargetEntity.ApplyDamage(msg);
                    lastAttackedTargets.Add(attackTargetEntity);
                    break;
                }
            }
        }
    }

    private IEnumerator UpdatePath()
    {
        while (!dead)
        {
            if (hasTarget)
            {
                if (state == State.Patrol)
                {
                    state = State.Tracking;
                    agent.speed = runSpeed;
                }

                if (agent.isOnNavMesh)
                {
                    agent.SetDestination(targetEntity.transform.position);
                    if (agent.pathStatus != NavMeshPathStatus.PathComplete)
                    {
                        agent.ResetPath();
                        yield return null;
                        agent.SetDestination(targetEntity.transform.position);
                    }
                }
            }
            else
            {
                if (state != State.Patrol)
                {
                    state = State.Patrol;
                    agent.speed = patrolSpeed;
                }

                if (agent.isOnNavMesh && agent.remainingDistance < 1f)
                {
                    var pt = Utility.GetRandomPointOnNavMesh(transform.position, 20f, NavMesh.AllAreas);
                    agent.SetDestination(pt);
                }

                var cols = Physics.OverlapSphere(eyeTransform.position, viewDistance, whatIsTarget);
                foreach (var col in cols)
                {
                    var le = col.GetComponent<LivingEntity>();
                    if (le != null && !le.dead)
                    {
                        targetEntity = le;
                        break;
                    }
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    public override bool ApplyDamage(DamageMessage msg)
    {
        if (!base.ApplyDamage(msg)) return false;

        if (targetEntity == null)
            targetEntity = msg.damager.GetComponent<LivingEntity>();

        EffectManager.Instance.PlayHitEffect(
            msg.hitPoint, msg.hitNormal, transform, EffectManager.EffectType.Flesh
        );
        audioPlayer.PlayOneShot(hitClip);
        return true;
    }

    public void BeginAttack()
    {
        state = State.AttackBegin;
        agent.isStopped = true;
        animator.SetTrigger("Attack");
    }

    public void EnableAttack()
    {
        state = State.Attacking;
        lastAttackedTargets.Clear();
    }

    public void DisableAttack()
    {
        state = State.Tracking;
        agent.isStopped = false;
        if (hasTarget && agent.isOnNavMesh)
            agent.SetDestination(targetEntity.transform.position);
    }

    private bool IsTargetOnSight(Transform target)
    {
        return Vector3.Distance(target.position, eyeTransform.position) <= viewDistance;
    }

    public override void Die()
    {
        base.Die();

        if (Random.value < cardDropChance)
        {
            float totalWeight = 0f;
            foreach (var card in dropCards)
            {
                if (card.prefab != null && card.weight > 0f)
                    totalWeight += card.weight;
            }

            if (totalWeight > 0f)
            {
                float pick = Random.value * totalWeight;
                float cumulative = 0f;

                foreach (var card in dropCards)
                {
                    if (card.prefab == null || card.weight <= 0f) continue;

                    cumulative += card.weight;
                    if (pick <= cumulative)
                    {
                        Vector3 spawnPos = new Vector3(transform.position.x, 3f, transform.position.z);
                        Instantiate(card.prefab, spawnPos, Quaternion.identity);
                        Debug.Log($"[Card Dropped] {card.prefab.name}");
                        break;
                    }
                }
            }
        }

        GetComponent<Collider>().enabled = false;
        agent.enabled = false;

        animator.applyRootMotion = true;
        animator.SetTrigger("Die");

        if (deathClip != null)
            audioPlayer.PlayOneShot(deathClip);
    }
}
