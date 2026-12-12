
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    // Animation Variables
    private Animator animator;
    private bool isRunning;

    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Find Animator on Player 
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator not found on Player or its children!");
            enabled = false;
            return;
        }

        // Find Main Camera if not assigned
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null)
        {
            Debug.LogError("Camera not found!");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        // Read keyboard input
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Camera-relative movement
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * z + right * x;
        move = Vector3.ClampMagnitude(move, 1f);

        // Walking or running
        float speed = Input.GetKey(KeyCode.LeftShift)
            ? runSpeed : walkSpeed;

        // Walking and Running Animation
        isRunning = Input.GetKey(KeyCode.LeftShift)
            && move.magnitude > 0.1f;

        animator.SetFloat(
            "Speed",
            move.magnitude * (isRunning ? 1f : 0.5f)
        );

        // Rotate towards movement direction
        if (move.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(move),
                12f * Time.deltaTime
            );
        }

        // Ground and jump
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (controller.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            animator.SetTrigger("Jump");
        }

        // Attack Animation
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply movement
        Vector3 finalMovement =
            move * speed + Vector3.up * velocity.y;

        controller.Move(finalMovement * Time.deltaTime);

        // Update grounded state after movement
        animator.SetBool("IsGrounded", controller.isGrounded);
    }
}
