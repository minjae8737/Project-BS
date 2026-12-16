using System;
using UnityEngine;

public enum StatRoundingMode
{
    None,
    Round
}

[Serializable]
public class StatRule : IEnumRow<StatType>
{
    [SerializeField] private string statTypeName;
    [SerializeField, HideInInspector] private StatType statType;
    [SerializeField] private StatModifierType statModifierType;
    [SerializeField] private StatRoundingMode statRoundingMode;
    [SerializeField] private float minValue;
    [SerializeField] private float maxValue = float.MaxValue;
    
    public string StatTypeName => statTypeName;
    public StatType Type => statType;
    public StatModifierType StatModifierType => statModifierType;
    public StatRoundingMode StatRoundingMode => statRoundingMode;
    public float MinValue => minValue;
    public float MaxValue => maxValue;

    public StatRule() { }


    public StatRule(StatType type, StatModifierType statModifierType, StatRoundingMode statRoundingMode, float minValue)
    {
        statType = type;
        this.statModifierType = statModifierType;
        this.statRoundingMode = statRoundingMode;
        this.minValue = minValue;
        RefreshName();
    }

    public float Apply(float value)
    {
        switch (statRoundingMode)
        {
            case StatRoundingMode.Round:
                value = (float)Math.Round(value, MidpointRounding.AwayFromZero);
                break;
        }

        value = Mathf.Clamp(value, minValue, maxValue);
        
        return value;
    }

    public void RefreshName()
    {
        statTypeName = statType.ToString();
    }
}