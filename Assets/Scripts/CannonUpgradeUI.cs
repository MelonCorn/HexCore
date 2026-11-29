using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CannonUpgradeUI : MonoBehaviour
{
    [SerializeField] private CannonUpgradeManager upgradeManager;
    [SerializeField] private CoreUpgradeManager coreUpgradeManager;
    [SerializeField] private CurrencyManager currency;

    [SerializeField] private Transform content;
    [SerializeField] private ShardUpgradeItemUI shardItemPrefab;

    [SerializeField] private TextMeshProUGUI cannonNameText;

    [SerializeField] private CoreUpgradeItemUI coreItemPrefab;


    private CannonDataSO _selectedCannon;

    private readonly List<ShardUpgradeItemUI> _shardItems = new();
    private readonly List<CoreUpgradeItemUI> _coreItems = new();

    private void OnEnable()
    {
        upgradeManager.OnUpgraded += ShardUpgraded;
        currency.OnShardChanged += ShardChanged;

        coreUpgradeManager.OnUpgraded += CoreUpgraded;
        currency.OnCoreChanged += CoreChanged;

        RefreshAll();
    }

    private void OnDisable()
    {
        upgradeManager.OnUpgraded -= ShardUpgraded;
        currency.OnShardChanged -= ShardChanged;

        coreUpgradeManager.OnUpgraded -= CoreUpgraded;
        currency.OnCoreChanged -= CoreChanged;
    }

    // 업그레이드 항목
    public void Show(CannonDataSO cannonData)
    {
        if (upgradeManager.TryGetUpgradeData(cannonData, out var upgradeData) == false)
            return;

        // 항목 정리
        ClearItems();

        _selectedCannon = cannonData;

        cannonNameText.text = cannonData.cannonName + " Cannon";

        // 조각 업그레이드 항목 생성
        foreach (var def in cannonData.shardUpgrades)
        {
            ShardUpgradeItemUI item = Instantiate(shardItemPrefab, content);

            item.Initialize(cannonData, upgradeData, def, upgradeManager, currency);

            _shardItems.Add(item);
        }

        // 코어 업그레이드 항목 생성
        foreach (var definition in cannonData.coreUpgrades)
        {
            CoreUpgradeItemUI item = Instantiate(coreItemPrefab, content);

            item.Initialize(cannonData, definition, coreUpgradeManager, currency);

            _coreItems.Add(item);
        }
    }

    // 조각 업그레이드 이벤트
    private void ShardUpgraded(CannonDataSO cannonData, CannonUpgradeType type)
    {
        if (_selectedCannon == cannonData)
        {
            RefreshShardItems();
        }
    }

    // 조각 변화 이벤트
    private void ShardChanged(double shard)
    {
        RefreshShardItems();
    }
    
    // 조각 항목 갱신
    private void RefreshShardItems()
    {
        foreach (ShardUpgradeItemUI item in _shardItems)
        {
            item.Refresh();
        }
    }


    // 코어 업그레이드 이벤트
    private void CoreUpgraded(CannonDataSO data, CoreUpgradeType type)
    {
        if (_selectedCannon == data)
            RefreshCoreItems();
    }

    // 코어 변화 이벤트
    private void CoreChanged(int core)
    {
        RefreshCoreItems();
    }

    // 코어 항목 갱신
    private void RefreshCoreItems()
    {
        foreach (CoreUpgradeItemUI item in _coreItems)
        {
            item.Refresh();
        }
    }

    // 전체 갱신
    private void RefreshAll()
    {
        RefreshShardItems();

        RefreshCoreItems();
    }

    // 항목 정리
    private void ClearItems()
    {
        foreach (ShardUpgradeItemUI item in _shardItems)
        {
            item.gameObject.SetActive(false);

            Destroy(item.gameObject);
        }

        _shardItems.Clear();



        foreach (CoreUpgradeItemUI item in _coreItems)
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        _coreItems.Clear();
    }

    // 환생 후 리셋
    public void ResetUI()
    {
        ClearItems();

        _selectedCannon = null;
    }
}