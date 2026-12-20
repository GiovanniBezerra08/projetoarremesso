
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupRadius = 1.5f;
    public Transform holdPoint;

    [Header("Throw Settings")]
    public float throwSpeed = 10f;
    public float throwRange = 6f;

    private ThrowableObject heldObject;
    private Camera mainCamera;
    private Collider2D playerCollider;

    private void Awake()
    {
        mainCamera = Camera.main;
        playerCollider = GetComponent<Collider2D>();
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
    }

    private void TryPickUp()
    {
        if (heldObject != null)
            return;

        Collider2D[] objects = Physics2D.OverlapCircleAll(
            transform.position,
            pickupRadius
        );

        ThrowableObject nearestObject = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D col in objects)
        {
            ThrowableObject throwable =
                col.GetComponent<ThrowableObject>();

            if (throwable == null || throwable.IsHeld ||
                throwable.IsThrown)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                throwable.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestObject = throwable;
            }
        }

        if (nearestObject != null)
        {
            heldObject = nearestObject;
            heldObject.PickUp(holdPoint);
        }
    }

    private void TryThrow()
    {
        if (heldObject == null)
            return;

        if (mainCamera == null)
            return;

        // Converte a posição do mouse para coordenadas do mundo
        Vector3 mousePosition = Mouse.current.position.ReadValue();

        mousePosition.z = -mainCamera.transform.position.z;

        Vector3 worldMousePosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        // Calcula a direção entre o objeto e o cursor
        Vector2 direction =
            (Vector2)worldMousePosition -
            (Vector2)heldObject.transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        heldObject.Throw(
            direction.normalized,
            throwSpeed,
            throwRange,
            playerCollider
        );

        heldObject = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            pickupRadius
        );
    }
}
