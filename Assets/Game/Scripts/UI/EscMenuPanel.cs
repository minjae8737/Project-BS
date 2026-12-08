using UnityEngine;
using UnityEngine.UI;

public class EscMenuPanel : UIPanel
{
    [SerializeField] private Button resumeButton;

    protected override void Awake()
    {
        base.Awake();
        
        resumeButton.onClick.AddListener(OnClickResumeButton);
    }
    
    private void OnClickResumeButton()
    {
        UIManager.Instance.Close();
    }
}