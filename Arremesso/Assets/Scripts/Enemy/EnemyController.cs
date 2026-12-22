
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    // Estados internos do inimigo.
    private enum EnemyState
    {
        Idle,
        Chasing,
        PreparingAttack,
        Recovering,
        Knockback,
        Dead
    }

    private EnemyState currentState = EnemyState.Idle;

    [Header("Vision Settings")]
    [Tooltip("Distância máxima para detectar o jogador.")]
    public float detectionRadius = 6f;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    [Header("Attack Settings")]
    public float attackRange = 1.2f;
    public float attackDamage = 1f;
    public float preparationTime = 0.7f;
    public float attackCooldown = 1.5f;

    [Header("Health Settings")]
    public float maxHealth = 3f;
    public HealthBar healthBar;

    [Header("Knockback Settings")]
    public float knockbackForce = 2f;
    public float knockbackDuration = 0.15f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private PlayerHealth playerHealth;

    private float currentHealth;
    private float stateTimer;

    private Vector2 knockbackDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Impede que o inimigo incline ou gire.
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        currentHealth = maxHealth;
    }

    private void Start()
    {
        // Procura o jogador pela Tag.
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth =
                playerObject.GetComponent<PlayerHealth>();
        }

        UpdateHealthBar();
    }

    private void Update()
    {
        if (currentState == EnemyState.Dead)
            return;

        if (player == null)
        {
            currentState = EnemyState.Idle;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        UpdateFacingDirection();

        switch (currentState)
        {
            case EnemyState.Idle:
                if (distance <= detectionRadius)
                {
                    currentState = EnemyState.Chasing;
                }
                break;

            case EnemyState.Chasing:
                if (distance > detectionRadius)
                {
                    currentState = EnemyState.Idle;
                }
                else if (distance <= attackRange)
                {
                    StartAttackPreparation();
                }
                break;

            case EnemyState.PreparingAttack:
                stateTimer -= Time.deltaTime;

                // O jogador conseguiu escapar.
                if (distance > attackRange)
                {
                    currentState = EnemyState.Chasing;
                }
                else if (stateTimer <= 0f)
                {
                    ExecuteAttack();
                }
                break;

            case EnemyState.Recovering:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f)
                {
                    currentState = distance <= detectionRadius
                        ? EnemyState.Chasing
                        : EnemyState.Idle;
                }
                break;

            case EnemyState.Knockback:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f)
                {
                    currentState = distance <= detectionRadius
                        ? EnemyState.Chasing
                        : EnemyState.Idle;
                }
                break;
        }
    }

    private void FixedUpdate()
    {
        if (currentState == EnemyState.Dead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        switch (currentState)
        {
            case EnemyState.Chasing:
                MoveTowardsPlayer();
                break;

            case EnemyState.Knockback:
                rb.linearVelocity =
                    knockbackDirection * knockbackForce;
                break;

            default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    // -------------------------
    // MOVIMENTAÇÃO
    // -------------------------

    private void MoveTowardsPlayer()
    {
        if (player == null)
            return;

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        rb.linearVelocity = direction * moveSpeed;
    }

    private void UpdateFacingDirection()
    {
        if (spriteRenderer == null || player == null)
            return;

        float difference =
            player.position.x - transform.position.x;

        if (difference > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (difference < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }

    // -------------------------
    // ATAQUE
    // -------------------------

    private void StartAttackPreparation()
    {
        currentState = EnemyState.PreparingAttack;
        stateTimer = preparationTime;

        // Futuramente: ativar animação de preparação.
    }

    private void ExecuteAttack()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Confirma novamente o alcance antes de causar dano.
        if (distance <= attackRange && playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
        }

        // Futuramente: ativar animação de ataque.

        currentState = EnemyState.Recovering;
        stateTimer = attackCooldown;
    }

    // -------------------------
    // VIDA E DANO
    // -------------------------

    public void TakeDamage(float damage)
    {
        if (currentState == EnemyState.Dead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);

        UpdateHealthBar();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        currentState = EnemyState.Dead;

        rb.linearVelocity = Vector2.zero;

        // Futuramente: tocar animação de morte antes de destruir.
        Destroy(gameObject);
    }

    // -------------------------
    // IMPACTO E RECUO
    // -------------------------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentState == EnemyState.Dead)
            return;

        ThrowableObject throwable =
            collision.gameObject.GetComponent<ThrowableObject>();

        if (throwable == null || !throwable.IsThrown)
            return;

        TakeDamage(throwable.Damage);

        if (currentState != EnemyState.Dead)
        {
            Vector2 direction =
                (Vector2)transform.position -
                (Vector2)throwable.transform.position;

            ApplyKnockback(direction);
        }

        throwable.StopOnImpact();
    }

    private void ApplyKnockback(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        knockbackDirection = direction.normalized;

        currentState = EnemyState.Knockback;
        stateTimer = knockbackDuration;
    }

    // -------------------------
    // VISUALIZAÇÃO NO EDITOR
    // -------------------------

    private void OnDrawGizmosSelected()
    {
        // Raio de detecção.
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );

        // Alcance do ataque.
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}
