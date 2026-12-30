using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private LayerMask wallLayer;

    private Rigidbody rigid;
    private Vector3 moveDir;
    private float lastWallTime;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
    }

    public void Init()
    {
        lastWallTime = 0f;
        SetKinematic(false);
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
        for (int i = 0; i < other.contactCount; i++)
        {
            ContactPoint contact = other.GetContact(i);

            int mask = 1 << contact.otherCollider.gameObject.layer;
            float normalYAbs = Mathf.Abs(contact.normal.y);

            if ((wallLayer.value & mask) != 0 && normalYAbs <= 0.15f)
            {
                Vector3 wallDir = contact.point-transform.position;
                wallDir.y = 0f;
                wallDir.Normalize();
                
                if (Vector3.Dot(moveDir, wallDir) > 0.3f)
                {
                    lastWallTime = Time.fixedTime;
                }
            }
        }
    }
}