using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpRewardPanel : UIPanel
{
    [SerializeField] private List<RewardOptionCard> optionCards;
    public event Action<int> RewardSelected;

    protected override void Awake()
    {
        base.Awake();
        
        for (int i = 0; i < optionCards.Count; i++)
        {
            int index = i;
            optionCards[index].GetComponent<Button>().onClick.AddListener(() => OnCardClicked(index));
        }
    }

    public void ShowRewardOption(List<RewardOption> rewardOptions)
    {
        HideCards();
        
        for (int i = 0; i < rewardOptions.Count; i++)
        {
            optionCards[i].SetCard(rewardOptions[i]);
            optionCards[i].gameObject.SetActive(true);
        }
    }

    private void HideCards()
    {
        foreach (RewardOptionCard card in optionCards)
        {
           card.gameObject.SetActive(false); 
        }
    }
    
    private void OnCardClicked(int cardIndex)
    {
        RewardSelected?.Invoke(cardIndex);
    }
}