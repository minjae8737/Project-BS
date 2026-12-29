using UnityEngine;
using UnityEngine.Assertions;

public class PlayerPositionShaderSender : MonoBehaviour
{
    [SerializeField] private Transform target;
    private static readonly int PlayerPositionId = Shader.PropertyToID("_PlayerPosition");
    
    private void Awake()
    {
        Assert.IsNotNull(target, $"[{this}] Target이 Null입니다.");
    }

    private void LateUpdate()
    {
        Shader.SetGlobalVector(PlayerPositionId, target.position);
    }
}