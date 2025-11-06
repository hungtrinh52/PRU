using UnityEngine;

public class BossController : MonoBehaviour
{
    // --- Cài đặt Tấn công Thường ---
    [Header("Cài đặt Tấn công Thường")]
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public int attackDamage = 10;
    public LayerMask playerLayer;

    // --- Cài đặt Skill Cast/Spell ---
    [Header("Cài đặt Skill Cast/Spell")]
    [Tooltip("Prefab của hiệu ứng cánh tay hố đen.")]
    public GameObject spellPrefab;
    public float castRange = 8f; // Phạm vi dùng kỹ năng từ xa
    public float castCooldown = 5f;
    public int spellMultiplier = 2; // Sát thương Spell = attackDamage * multiplier

    // Biến nội bộ
    private float nextAttackTime = 0f;
    private float nextCastTime = 0f;
    private Animator animator;
    private Transform player;

    void Start()
    {
        animator = GetComponent<Animator>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
     
        else if (distanceToPlayer > attackRange && distanceToPlayer <= castRange)
        {
            if (Time.time >= nextCastTime)
            {
                StartCastingSpell();
            }
        }
    }


    void AttackPlayer()
    {
        // 1. Kích hoạt Animation Tấn công
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // 2. Gây sát thương (Kiểm tra va chạm trong phạm vi attackRange)
        Collider2D hitPlayer = Physics2D.OverlapCircle(transform.position, attackRange, playerLayer);

        if (hitPlayer != null)
        {
            // Gây sát thương cho người chơi
            PlayerHealth playerHealth = hitPlayer.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }

   
    public void StartCastingSpell()
    {
        if (Time.time >= nextCastTime)
        {
            if (animator != null)
            {
                animator.SetTrigger("CastSpell");
            }
            nextCastTime = Time.time + castCooldown;
        }
    }

    public void TransitionToSpell()
    {
        PerformSpellAttack();
        if (animator != null)
        {
            animator.Play("Idle");
        }
        Debug.Log("Boss đã tạo Spell và chuyển về Idle.");
    }

    void PerformSpellAttack()
    {
        if (player == null || spellPrefab == null)
        {
            Debug.LogError("LỖI: Spell Prefab chưa được gán trong Inspector hoặc Player không tồn tại!");
            return;
        }

        Vector3 targetPosition = player.position;
        GameObject spellEffect = Instantiate(spellPrefab, targetPosition, Quaternion.identity);

        SkillBoss spellDamageScript = spellEffect.GetComponent<SkillBoss>();
        if (spellDamageScript != null)
        {
            int totalSpellDamage = attackDamage * spellMultiplier;
            spellDamageScript.SetDamage(totalSpellDamage);
        }

    }

    // Vẽ Gizmo để dễ dàng thấy phạm vi tấn công
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange); // Phạm vi Tấn công Thường
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, castRange); // Phạm vi Tấn công Spell
    }
}