using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageResultPanel : UIPanel
{
    [SerializeField] private Button retryButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private TMP_Text text;
    [SerializeField] private AbilitySlotView[] abilitySlotViews;

    public event Action<StageResultChoice> ChoiceSelected;
    
    protected override void Awake()
    {
        base.Awake();
        
        retryButton.onClick.AddListener(OnClickRetryButton);
        mainMenuButton.onClick.AddListener(OnClickMainMenuButton);
    }

    public void SetResult(StageResult stageResult)
    {
        int totalSeconds = Mathf.FloorToInt(stageResult.SurvivalTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        text.text = $"처치 수: {stageResult.KillCount}\n생존 시간: {minutes:00}:{seconds:00}\n레벨: {stageResult.Level}";

        for (int i = 0; i < abilitySlotViews.Length; i++)
        {
            if (i < stageResult.OwnedAbilities.Count)
            {
                abilitySlotViews[i].Set(stageResult.OwnedAbilities[i]);
            }
            else
            {
                abilitySlotViews[i].ResetSlot();
            }
        }
    }

    public override bool TryHandleCancel()
    {
        OnClickMainMenuButton();
        return true;
    }

    private void OnClickRetryButton()
    {
        Debug.Log("스테이지 다시 시작");
        ChoiceSelected?.Invoke(StageResultChoice.Retry);
    }

    private void OnClickMainMenuButton()
    {
        Debug.Log("확인");
        ChoiceSelected?.Invoke(StageResultChoice.MainMenu);
    }
}
