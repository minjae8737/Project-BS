using UnityEngine;
using UnityEngine.UI;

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