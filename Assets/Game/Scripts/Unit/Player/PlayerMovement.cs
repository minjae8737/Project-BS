using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private float jumpHeight = 4f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float fallGravityMultiplier = 2f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private KnockbackVelocity knockbackVelocity;
    [SerializeField, Min(0)] private float knockbackStrength = 5f;
    [SerializeField, Min(0)] private float knockbackHeight = 0.2f;
    [SerializeField, Min(0)] private float knockbackDuration = 0.1f;

    private CharacterController controller;
    
    private Vector3 moveDir;
    private bool wasGrounded;
    private float verticalVelocity;
    private float horizontalVelocity;
    private float radius;
    private const float GroundedVerticalVelocity = -2f;
    private int jumpCount;
    private bool touchedGround;

    public Vector3 MoveDir => moveDir;
    public float Radius => radius;
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;
    public float HorizontalVelocity => horizontalVelocity;
    public float HeadHeight => controller.bounds.max.y;
    public float FootHeight => controller.bounds.min.y;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        radius = controller.radius;

        wasGrounded = controller.isGrounded;
        jumpCount = 0;
    }

    private void SetMoveDirection(Vector3 input)
    {
        moveDir = Vector3.ClampMagnitude(input, 1f);
    }

    public void Tick(Vector3 input, float moveSpeed, float deltaTime)
    {
        SetMoveDirection(input);
        
        // 넉백
        knockbackVelocity.Tick(deltaTime);

        // 중력
        ApplyGravity(moveSpeed, deltaTime);

        // 회전
        Rotate(deltaTime);
        
        // 이동
        Move(moveSpeed, deltaTime);
    }

    private void ApplyGravity(float moveSpeed, float deltaTime)
    {
        bool isFalling = verticalVelocity < 0f;
        bool isStandingOnGround = controller.isGrounded && isFalling;

        if (isStandingOnGround) // 땅에 서 있으면
        {
            float rad = controller.slopeLimit * Mathf.Deg2Rad;
            verticalVelocity = Mathf.Min(-moveSpeed * Mathf.Tan(rad), GroundedVerticalVelocity);

            if (touchedGround) jumpCount = 0;
        }
        else if (wasGrounded && isFalling) // 방금 땅을 벗어났으면
        {
            verticalVelocity = 0f;
        }
        else
        {
            float gravityMultiplier = isFalling ? fallGravityMultiplier : 1f;

            verticalVelocity += gravity * gravityMultiplier * deltaTime;
        }

        wasGrounded = controller.isGrounded;
    }

    private void Rotate(float deltaTime)
    {
        if (moveDir.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotateSpeed * deltaTime);
    }

    private void Move(float moveSpeed, float deltaTime)
    {
        Vector3 velocity = moveDir * moveSpeed;
        horizontalVelocity = velocity.magnitude;

        velocity.y = verticalVelocity;

        touchedGround = false;
        controller.Move((velocity + knockbackVelocity.GetVelocity()) * deltaTime);
    }

    public void Jump(int maxJumpCount)
    {
        if (jumpCount < maxJumpCount)
        {
            verticalVelocity = GetVelocityToReach(jumpHeight);
            jumpCount++;
        }
    }

    public void ApplyKnockback(KnockbackContext context)
    {
        knockbackVelocity.Apply(context, transform.position, transform.forward);
        float velocity = GetVelocityToReach(knockbackHeight);
        if (verticalVelocity > velocity) return;
        verticalVelocity = velocity;
    }

    private float GetVelocityToReach(float height)
    {
        return Mathf.Sqrt(height * gravity * -2f);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        int mask = 1 << hit.collider.gameObject.layer;
        bool isEnemy = (mask & enemyLayer.value) != 0;

        if (!isEnemy && hit.normal.y > 0.1f)
        {
            touchedGround = true;
        }

        if (!knockbackVelocity.IsFinished) return;

        if (isEnemy && hit.normal.y > 0.7f)
        {
            ApplyKnockback(new KnockbackContext(
                hit.gameObject.transform.position,
                knockbackStrength,
                knockbackDuration)
            );
        }
    }
}