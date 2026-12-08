using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(-1)]
public class UIManager : Singleton<UIManager>
{
    private Stack<UIPanel> panels;
    
    //FIXME Test
    [SerializeField] private UIPanel testPanel;
    
    protected override void Awake()
    {
        base.Awake();

        panels = new();
    }
    
    public void Open(UIPanel panel)
    {
        if (panels.TryPeek(out UIPanel prevTopPanel))
        {
            if (prevTopPanel == panel) return;
            
            prevTopPanel.Cover(EventSystem.current.currentSelectedGameObject);
        }

        panels.Push(panel);
        
        if (panel.PausesTime) GameManager.Instance.RequestPause();
        panel.Show();
        
        EventSystem.current.SetSelectedGameObject(panel.TakeFocusTarget());
    }
    
    public void Close()
    {
        if (!panels.TryPop(out UIPanel panel))
        {
            Debug.LogError($"[UIManager] UIPanel 스택이 비어있습니다.", this);
            return;
        }
        
        panel.Hide();
        if (panel.PausesTime) GameManager.Instance.RequestResume();
        
        if (!panels.TryPeek(out UIPanel topPanel)) 
            return;
        
        topPanel.Uncover();
        RefreshFocus(topPanel);
    }

    public bool TryHandleCancel()
    {
        if (panels.TryPeek(out UIPanel panel) && panel.CloseOnEsc)
        {
            Close();
            return true;
        }

        return false;
    }

    public void RefreshFocus(UIPanel panel)
    {
        if (panels.TryPeek(out UIPanel topPanel) && topPanel == panel)
        {
            EventSystem.current.SetSelectedGameObject(panel.TakeFocusTarget());
        }
    }

    #region Debug

    [ContextMenu("Open")]
    public void OpenFromInspector()
    {
        Open(testPanel);
    }

    [ContextMenu("Close")]
    public void CloseFromInspector()
    {
        Close();
    }
    
    #endregion
}