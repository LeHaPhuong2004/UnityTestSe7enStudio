
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovementManager : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -25f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private bool isDead;

    private static readonly int IsRunningHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");

    public bool IsMoving { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public bool IsDead => isDead;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (isDead) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(horizontal, 0f, vertical);
        input = Vector3.ClampMagnitude(input, 1f);

        // Get movement direction from camera
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up)
            : transform.forward;

        forward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        Vector3 moveDirection =
            forward * input.z + right * input.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        IsMoving = input.sqrMagnitude > 0.01f;

        // Jump and gravity
        if (controller.isGrounded)
        {
            if (verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity.y = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalMovement =
            moveDirection * moveSpeed + verticalVelocity;

        controller.Move(finalMovement * Time.deltaTime);

        // Update animation
        if (animator != null)
        {
            animator.SetBool(
                IsRunningHash,
                IsMoving && controller.isGrounded
            );
        }
    }

    public void Interact()
    {
        if (isDead || animator == null) return;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        IsMoving = false;
        verticalVelocity = Vector3.zero;

        Debug.Log("Player Die() called");

        if (animator == null)
        {
            Debug.LogError("Animator is NULL!");
            return;
        }

        animator.SetBool(IsRunningHash, false);
        animator.SetBool(IsDeadHash, true);

        Debug.Log("IsDead: " + animator.GetBool(IsDeadHash));
        Debug.Log("Animator: " + animator.name);
    }
}
