using UnityEngine;

public class EscMenuController : MonoBehaviour
{
    [SerializeField] private EscMenuPanel escMenuPanel;

    private void OnEnable()
    {
        GameManager.Instance.CancelUnhandled += HandleCancelUnhandled;
    }

    private void OnDisable()
    {
        if (GameManager.HasInstance)
            GameManager.Instance.CancelUnhandled -= HandleCancelUnhandled;
    }

    private void HandleCancelUnhandled()
    {
        UIManager.Instance.Open(escMenuPanel);
    }
}