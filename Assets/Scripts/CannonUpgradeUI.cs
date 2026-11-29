using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CannonUpgradeUI : MonoBehaviour
{
    [SerializeField] private CannonUpgradeManager upgradeManager;
    [SerializeField] private CurrencyManager currency;

    [SerializeField] private Transform content;
    [SerializeField] private UpgradeItemUI itemPrefab;

    [SerializeField] private TextMeshProUGUI cannonNameText;

    private CannonDataSO _selectedCannon;

    private readonly List<UpgradeItemUI> _items = new();

    private void OnEnable()
    {
        upgradeManager.OnUpgraded += Upgraded;
        currency.OnShardChanged += ShardChanged;

        RefreshAll();
    }

    private void OnDisable()
    {
        upgradeManager.OnUpgraded -= Upgraded;
        currency.OnShardChanged -= ShardChanged;
    }

    // 업그레이드 항목
    public void Show(CannonDataSO cannonData)
    {
        if (upgradeManager.TryGetUpgradeData(cannonData, out var upgradeData) == false)
            return;

        // 항목 정리
        ClearItems();

        _selectedCannon = cannonData;

        cannonNameText.text = cannonData.cannonName;

        // 업그레이드별 항목 생성
        foreach (var def in cannonData.upgrades)
        {
            UpgradeItemUI item = Instantiate(itemPrefab, content);

            item.Initialize(cannonData, upgradeData, def, upgradeManager, currency);

            _items.Add(item);
        }
    }

    // 업그레이드 이벤트
    private void Upgraded(CannonDataSO cannonData, CannonUpgradeType type)
    {
        if (_selectedCannon != cannonData)
            return;

        RefreshAll();
    }

    // 조각 변화 이벤트
    private void ShardChanged(double shard)
    {
        RefreshAll();
    }

    // 전체 갱신
    private void RefreshAll()
    {
        foreach (UpgradeItemUI item in _items)
        {
            item.Refresh();
        }
    }

    // 항목 정리
    private void ClearItems()
    {
        foreach (UpgradeItemUI item in _items)
        {
            item.gameObject.SetActive(false);

            Destroy(item.gameObject);
        }

        _items.Clear();
    }

    // 환생 후 리셋
    public void ResetUI()
    {
        ClearItems();

        _selectedCannon = null;
    }
}