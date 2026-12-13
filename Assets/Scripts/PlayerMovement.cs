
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
    private bool isSwordDrawn = false;
    private bool isSwordBusy = false;
    public GameObject waistSword;
    public GameObject handSword;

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
        if (controller.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            if (isRunning)
            {
                animator.SetTrigger("RunningJump");
            }
            else
            {
                animator.SetTrigger("Jump");
            }
        }

        // Draw or sheathe sword
        if (Input.GetKeyDown(KeyCode.E) && !isSwordBusy)
        {
            isSwordBusy = true;

            if (!isSwordDrawn)
            {
                animator.SetTrigger("DrawSword");
                isSwordDrawn = true;
            }
            else
            {
                animator.SetTrigger("SheatheSword");
                isSwordDrawn = false;
            }
        }

        // Attack Animation
        if (Input.GetMouseButtonDown(0))
        {
            if (isSwordDrawn)
            {
                animator.SetTrigger("Attack");
            }
            else
            {
                animator.SetTrigger("Punch");
            }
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

    public void SwitchSwordToHand()
        {
            waistSword.SetActive(false);
            handSword.SetActive(true);
        }

    public void SwitchSwordToWaist()
    {
        handSword.SetActive(false);
        waistSword.SetActive(true);
    }

    public void FinishSwordAction()
    {
        isSwordBusy = false;
    }

}
