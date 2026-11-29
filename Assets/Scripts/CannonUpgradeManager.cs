using System.Collections.Generic;
using System;
using UnityEngine;

public class CannonUpgradeManager : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;

    private readonly Dictionary<CannonDataSO, CannonUpgradeData> _upgradeDatas = new();

    public event Action<CannonDataSO, CannonUpgradeType> OnUpgraded;


    // 구매한 대포 업글 데이터 등록
    public CannonUpgradeData Register(CannonDataSO data)
    {
        // 있으면 바로 반환
        if (_upgradeDatas.TryGetValue(data, out var upgradeData))
            return upgradeData;

        //없으면 만들어서 등록 후 반환
        upgradeData = new CannonUpgradeData(data);

        _upgradeDatas.Add(data, upgradeData);

        return upgradeData;
    }

    // 대포별 업글 데이터 조회

    public bool TryGetUpgradeData(CannonDataSO data, out CannonUpgradeData upgradeData)
    {
        return _upgradeDatas.TryGetValue(data, out upgradeData);
    }

    // 업글 시도
    public bool TryUpgrade(CannonDataSO data, CannonUpgradeType type)
    {
        if (TryGetUpgradeData(data, out var upgradeData) == false)
            return false;

        if (upgradeData.SupportsUpgrade(type) == false)
            return false;

        if (upgradeData.IsMaxLevel(type) == true)
            return false;

        double cost = upgradeData.GetCost(type);
        double nextValue = upgradeData.GetNextValue(type);

        if (cost <= 0 || double.IsFinite(cost) == false)
            return false;

        if (nextValue <= 0 || double.IsFinite(nextValue) == false)
            return false;

        if (currency.TrySpendShard(cost) == false)
            return false;

        upgradeData.ApplyUpgrade(type);

        OnUpgraded?.Invoke(data, type);

        SoundManager.Instance.PlayUpgrade();

        return true;
    }


    // 환생용 업그레이드 리셋
    public void ResetUpgrades()
    {
        _upgradeDatas.Clear();
    }
}