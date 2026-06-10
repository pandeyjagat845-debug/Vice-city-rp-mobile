using UnityEngine;

/// <summary>
/// Player character controller with movement and animations
/// </summary>
public class PlayerCharacter : MonoBehaviour
{
    private PlayerData playerData;
    private CharacterController characterController;
    private Animator animator;
    private float moveSpeed = 5f;
    private Vector3 moveDirection;
    private float gravity = -9.81f;
    private float verticalVelocity = 0f;

    public void Initialize(PlayerData data)
    {
        playerData = data;
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
        if (animator != null)
            animator.SetBool("IsWalking", false);
    }

    private void Update()
    {
        HandleMovement();
        UpdateAnimations();
        UpdateStats();
    }

    private void HandleMovement()
    {
        if (characterController == null) return;

        // Get input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveDirection = new Vector3(horizontal, 0, vertical).normalized;

        // Apply gravity
        if (characterController.isGrounded)
            verticalVelocity = 0f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        moveDirection.y = verticalVelocity;
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);

        // Rotate player
        if (moveDirection.magnitude > 0.1f)
            transform.rotation = Quaternion.LookRotation(new Vector3(moveDirection.x, 0, moveDirection.z));
    }

    private void UpdateAnimations()
    {
        if (animator == null) return;

        bool isMoving = moveDirection.magnitude > 0.1f;
        animator.SetBool("IsWalking", isMoving);
    }

    private void UpdateStats()
    {
        // Decrease hunger and thirst over time
        playerData.hunger = Mathf.Max(0, playerData.hunger - Time.deltaTime * 0.01f);
        playerData.thirst = Mathf.Max(0, playerData.thirst - Time.deltaTime * 0.01f);

        if (playerData.hunger <= 0 || playerData.thirst <= 0)
            PlayerManager.Instance.TakeDamage(1);
    }

    public void Eat(int amount)
    {
        playerData.hunger = Mathf.Min(100, playerData.hunger + amount);
    }

    public void Drink(int amount)
    {
        playerData.thirst = Mathf.Min(100, playerData.thirst + amount);
    }
}
