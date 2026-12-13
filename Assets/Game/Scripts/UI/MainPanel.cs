using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// TODO 기능이 추가될때 UIPanel 로 변경후 구현
/// </summary>
public class MainPanel : MonoBehaviour
{
    [SerializeField] private Button startButton;

    private void Awake()
    {
        startButton.onClick.AddListener(OnClickStartButton);
    }

    private void OnClickStartButton()
    {
        GameManager.Instance.RequestStartStage().Forget();
    }
}