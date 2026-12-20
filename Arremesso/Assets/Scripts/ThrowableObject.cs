

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ThrowableObject : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damage = 1;

    public bool IsHeld { get; private set; }
    public bool IsThrown { get; private set; }

    public int Damage => damage;

    private Rigidbody2D rb;
    private Collider2D objectCollider;
    private Collider2D ignoredPlayerCollider;

    private Vector2 throwStartPosition;
    private float maxRange;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        objectCollider = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (!IsThrown)
            return;

        float distance = Vector2.Distance(
            throwStartPosition,
            transform.position
        );

        if (distance >= maxRange)
        {
            StopThrowing();
        }
    }

    public void PickUp(Transform holdPoint)
    {
        IsHeld = true;
        IsThrown = false;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        objectCollider.enabled = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Throw(
        Vector2 direction,
        float speed,
        float range,
        Collider2D playerCollider
    )
    {
        if (!IsHeld)
            return;

        IsHeld = false;
        IsThrown = true;

        transform.SetParent(null);

        objectCollider.enabled = true;

        // Ignora o jogador durante o arremesso
        ignoredPlayerCollider = playerCollider;

        if (ignoredPlayerCollider != null)
        {
            Physics2D.IgnoreCollision(
                objectCollider,
                ignoredPlayerCollider,
                true
            );
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;

        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;

        throwStartPosition = transform.position;
        maxRange = range;

        rb.linearVelocity = direction.normalized * speed;
    }

    public void StopOnImpact()
    {
        if (!IsThrown)
            return;

        StopThrowing();
    }

    private void StopThrowing()
    {
        IsThrown = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        objectCollider.enabled = true;

        // Restaura a colisão com o jogador
        if (ignoredPlayerCollider != null)
        {
            Physics2D.IgnoreCollision(
                objectCollider,
                ignoredPlayerCollider,
                false
            );

            ignoredPlayerCollider = null;
        }
    }
}
