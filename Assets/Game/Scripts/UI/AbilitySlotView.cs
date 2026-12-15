using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilitySlotView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text nameText;

    public void Set(ResultAbilityDto dto)
    {
        icon.sprite = dto.Icon;
        levelText.text = dto.Level > 0 ? $"Lv.{dto.Level}" : string.Empty;
        nameText.text = dto.DisplayName ?? string.Empty;
    }

    public void ResetSlot()
    {
        icon.sprite = null;
        levelText.text = string.Empty;
        nameText.text = string.Empty;
    }
}