using UnityEngine;
using UnityEngine.UI;

public class EscMenuPanel : UIPanel
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainButton;

    protected override void Awake()
    {
        base.Awake();
        
        resumeButton.onClick.AddListener(OnClickResumeButton);
        mainButton.onClick.AddListener(OnClickMainButton);
    }
    
    private void OnClickResumeButton()
    {
        UIManager.Instance.Close();
    }

    private void OnClickMainButton()
    {
        GameManager.Instance.RequestReturnToMain();
    }
}