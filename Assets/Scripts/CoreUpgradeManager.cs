using System;
using System.Collections.Generic;
using UnityEngine;

public class CoreUpgradeManager : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private CannonManager cannonManager;

    public const int UpgradeCost = 1;

    private readonly Dictionary<CannonDataSO, ProjectileAbilityData> _abilityDatas = new();

    public event Action<CannonDataSO, CoreUpgradeType> OnUpgraded;

    // 능력 데이터 조회
    public ProjectileAbilityData GetAbilityData(CannonDataSO data)
    {
        return _abilityDatas.TryGetValue(data, out var abilities) ? abilities : default;
    }
    
    // 업글 레벨 조회
    public int GetLevel(CannonDataSO data, CoreUpgradeType type)
    {
        var abilities = GetAbilityData(data);

        return type switch
        {
            CoreUpgradeType.Ricochet => abilities.Ricochet,
            CoreUpgradeType.Split => abilities.Split,
            CoreUpgradeType.Piercing => abilities.Piercing,
            _ => 0
        };
    }

    // 업글 시도
    public bool TryUpgrade(CannonDataSO data, CoreUpgradeType type)
    {
        if (data == null || cannonManager.IsOwned(data) == false)
            return false;

        CoreUpgradeDef definition = data.coreUpgrades.Find(upgrade => upgrade.type == type);

        if (definition == null)
            return false;

        int level = GetLevel(data, type);

        if (level >= definition.maxLevel)
            return false;

        if (currency.TrySpendCore(UpgradeCost) == false)
            return false;

        ApplyUpgrade(data, type);

        OnUpgraded?.Invoke(data, type);

        SoundManager.Instance.PlayUpgrade();

        return true;
    }

    // 업글 데이터 갱신
    private void ApplyUpgrade(CannonDataSO data, CoreUpgradeType type)
    {
        var abilities = GetAbilityData(data);

        switch (type)
        {
            case CoreUpgradeType.Ricochet:
                abilities.Ricochet++;
                break;

            case CoreUpgradeType.Split:
                abilities.Split++;
                break;

            case CoreUpgradeType.Piercing:
                abilities.Piercing++;
                break;
        }

        _abilityDatas[data] = abilities;
    }
}