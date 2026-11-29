using System.Collections.Generic;
using System;

public class CannonUpgradeData
{
    private class UpgradeState
    {
        public CannonUpgradeDef Definition;
        public int Level;
        public double Value;
    }

    private readonly Dictionary<CannonUpgradeType, UpgradeState> _states = new();

    public CannonUpgradeData(CannonDataSO data)
    {
        foreach (var def in data.shardUpgrades)
        {
            _states.Add(def.type, new UpgradeState
            {
                Definition = def,
                Level = 0,
                Value = def.baseValue
            });
        }
    }

    // 지원타입확인
    public bool SupportsUpgrade(CannonUpgradeType type)
    {
        return _states.ContainsKey(type);
    }
    // 레벨확인
    public int GetLevel(CannonUpgradeType type)
    {
        return _states[type].Level;
    }
    // 최대 레벨 확인
    public int GetMaxLevel(CannonUpgradeType type)
    {
        return _states[type].Definition.maxLevel;
    }
    // 능력치확인
    public double GetValue(CannonUpgradeType type)
    {
        return _states[type].Value;
    }
    // 최대레벨 여부 확인
    public bool IsMaxLevel(CannonUpgradeType type)
    {
        UpgradeState state = _states[type];

        int maxLevel = state.Definition.maxLevel;

        return maxLevel > 0 && state.Level >= maxLevel;
    }
    // 비용확인
    public double GetCost(CannonUpgradeType type)
    {
        UpgradeState state = _states[type];

        return Math.Ceiling(
            state.Definition.baseCost *
            Math.Pow(state.Definition.costMultiplier, state.Level)
        );
    }
    // 다음레벨능력치확인

    public double GetNextValue(CannonUpgradeType type)
    {
        UpgradeState state = _states[type];

        CannonUpgradeDef definition = state.Definition;

        int nextLevel = state.Level + 1;

        return definition.growthType switch
        {
            UpgradeGrowthType.Add =>
                definition.baseValue +
                definition.growthValue * nextLevel,

            UpgradeGrowthType.Multi =>
                definition.baseValue *
                Math.Pow(definition.growthValue, nextLevel),

            _ => 0
        };
    }
    // 업글확정
    internal void ApplyUpgrade(CannonUpgradeType type)
    {
        UpgradeState state = _states[type];

        state.Value = GetNextValue(type);
        state.Level++;
    }
}