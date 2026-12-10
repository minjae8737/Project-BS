using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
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

        if (panel.InputBlockDuration > 0)
        {
            InputBlockRoutine(panel).Forget();
        }
        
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

    private static async UniTaskVoid InputBlockRoutine(UIPanel panel)
    {
        GameManager.Instance.RequestInputBlock();
        await UniTask.Delay(TimeSpan.FromSeconds(panel.InputBlockDuration), DelayType.UnscaledDeltaTime, PlayerLoopTiming.PostLateUpdate, panel.destroyCancellationToken); // 짧은 대기 
        GameManager.Instance.RequestInputUnblock();
    }

    public bool TryHandleCancel()
    {
        if (panels.TryPeek(out UIPanel panel))
        {
            return panel.TryHandleCancel();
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
    private void OpenFromInspector()
    {
        Open(testPanel);
    }

    [ContextMenu("Close")]
    private void CloseFromInspector()
    {
        Close();
    }
    
    #endregion
}