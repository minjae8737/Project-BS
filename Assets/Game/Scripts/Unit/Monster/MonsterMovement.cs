using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 10f;

    private Rigidbody rigid;
    private Vector3 moveDir;
    private float lastWallTime;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
    }

    private void SetMoveDirection(Vector3 input)
    {
        input.y = 0;
        moveDir = Vector3.ClampMagnitude(input, 1f);
    }

    public void Tick(Vector3 input, float moveSpeed, float deltaTime)
    {
        SetMoveDirection(input);

        // 회전
        Rotate(deltaTime);

        // 이동
        Move(moveSpeed);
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

    private void Move(float moveSpeed)
    {
        Vector3 velocity = moveDir * moveSpeed;

        velocity.y = Time.fixedTime - lastWallTime < 0.05f ? moveSpeed : rigid.linearVelocity.y;
        
        rigid.linearVelocity = velocity;
    }

    public void Stop()
    {
        SetMoveDirection(Vector3.zero);
        Move(0);
    }

    public void SetKinematic(bool isKinematic)
    {
        rigid.isKinematic = isKinematic;
    }

    private void OnCollisionStay(Collision other)
    {
        foreach (ContactPoint point in other.contacts)
        {
            float normalYAbs = Mathf.Abs(point.normal.y);

            if (0f <= normalYAbs && normalYAbs <= 0.15f && Vector3.Dot(moveDir, transform.forward) > 0f)
            {
                lastWallTime = Time.fixedTime;
            }
        }
    }
}