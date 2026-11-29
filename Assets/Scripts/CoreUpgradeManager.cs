using System;
using System.Collections.Generic;
using UnityEngine;

public class CoreUpgradeManager : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private CannonManager cannonManager;

    public const int UpgradeCost = 1;

    private readonly Dictionary<(CannonDataSO, CoreUpgradeType), int> _levels = new();

    public event Action<CannonDataSO, CoreUpgradeType> OnUpgraded;

    public int GetLevel(CannonDataSO data, CoreUpgradeType type)
    {
        return _levels.TryGetValue((data, type), out int level) ? level : 0;
    }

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

        _levels[(data, type)] = level + 1;

        OnUpgraded?.Invoke(data, type);

        return true;
    }
}