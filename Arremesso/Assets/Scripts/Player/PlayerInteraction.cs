using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupRadius = 1.5f;
    public Transform holdPoint;

    [Header("Throw Settings")]
    public float throwSpeed = 10f;
    public float throwRange = 5f;
    public float throwDelay = 0.25f;

    [Header("Throw Animation")]
    public float throwAnimationDuration = 0.6f;

    private ThrowableObject heldObject;

    private Camera mainCamera;
    private Collider2D playerCollider;
    private Animator animator;
    private PlayerMovement playerMovement;

    public bool IsHoldingObject => heldObject != null;

    public bool IsThrowing { get; private set; }

    private void Awake()
    {
        mainCamera = Camera.main;
        playerCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryPickUp();
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryThrow();
        }

        if (animator != null)
        {
            animator.SetBool("IsHolding", IsHoldingObject);
        }
    }

    private void TryPickUp()
    {
        if (heldObject != null || IsThrowing)
            return;

        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                pickupRadius
            );

        ThrowableObject closestObject = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearby in nearbyObjects)
        {
            ThrowableObject throwable =
                nearby.GetComponent<ThrowableObject>();

            if (throwable == null)
                continue;

            if (throwable.IsHeld || throwable.IsThrown)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                nearby.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = throwable;
            }
        }

        if (closestObject != null)
        {
            heldObject = closestObject;
            heldObject.PickUp(holdPoint);
        }
    }

    private void TryThrow()
    {
        if (heldObject == null || IsThrowing)
            return;

        StartCoroutine(ThrowRoutine());
    }

    private IEnumerator ThrowRoutine()
    {
        if (heldObject == null)
            yield break;

        ThrowableObject objectToThrow = heldObject;

        // Vira para o mouse antes da animação.
        if (playerMovement != null)
        {
            playerMovement.FaceMouse();
        }

        // Trava a direção durante o arremesso.
        IsThrowing = true;

        // Ativa a animação.
        if (animator != null)
        {
            animator.SetTrigger("Throw");
        }

        // Aguarda o momento do lançamento.
        yield return new WaitForSeconds(throwDelay);

        if (Mouse.current == null || mainCamera == null)
        {
            IsThrowing = false;
            yield break;
        }

        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        mousePosition.z =
            -mainCamera.transform.position.z;

        Vector3 worldMousePosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector2 direction =
            worldMousePosition -
            objectToThrow.transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            objectToThrow.Throw(
                direction.normalized,
                throwSpeed,
                throwRange,
                playerCollider
            );

            heldObject = null;
        }

        // Aguarda o restante da animação.
        float remainingTime = Mathf.Max(
            0f,
            throwAnimationDuration - throwDelay
        );

        yield return new WaitForSeconds(remainingTime);

        // Libera a direção novamente.
        IsThrowing = false;
    }
}
