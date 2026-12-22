using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 10f;

    private Rigidbody rigid;
    private Vector3 moveDir;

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

        velocity.y = rigid.linearVelocity.y;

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
}