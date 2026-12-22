using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerInteraction interaction;
    private Camera mainCamera;

    private Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        interaction = GetComponent<PlayerInteraction>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        ReadMovement();
        UpdateAnimations();
        UpdateFacingDirection();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }

    private void ReadMovement()
    {
        movement = Vector2.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;

        movement = movement.normalized;
    }

    private void UpdateAnimations()
    {
        if (animator == null)
            return;

        animator.SetBool(
            "IsMoving",
            movement.sqrMagnitude > 0.01f
        );
    }

    private void UpdateFacingDirection()
    {
        if (interaction != null && interaction.IsThrowing)
            return;

        if (interaction != null && interaction.IsHoldingObject)
        {
            FaceMouse();
        }
        else
        {
            FaceMovement();
        }
    }

    private void FaceMovement()
    {
        if (spriteRenderer == null)
            return;

        if (movement.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (movement.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }

    public void FaceMouse()
    {
        if (mainCamera == null ||
            spriteRenderer == null ||
            Mouse.current == null)
            return;

        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        mousePosition.z =
            -mainCamera.transform.position.z;

        Vector3 worldMousePosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        spriteRenderer.flipX =
            worldMousePosition.x < transform.position.x;
    }
}

