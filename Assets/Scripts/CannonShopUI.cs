using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class CannonShopUI : MonoBehaviour
{
    [SerializeField] private CannonManager cannonManager;
    [SerializeField] private CannonUpgradeUI upgradeUI;
    [SerializeField] private CurrencyManager currency;

    [SerializeField] private Transform content;
    [SerializeField] private CannonSlotUI slotPrefab;

    [SerializeField] private UpgradePanelSlide panelSlide;

    private readonly List<CannonSlotUI> _slots = new();

    private CannonDataSO _selectedCannon;

    private void Start()
    {
        CreateSlots();
    }

    private void CreateSlots()
    {
        var prefabs = cannonManager.CannonPrefabs.OrderBy(cannon => cannon.Data.slotOrder);

        foreach (CannonBase prefab in prefabs)
        {
            CannonSlotUI slot = Instantiate(slotPrefab,content);

            slot.Initialize(prefab.Data, cannonManager, this, currency);

            _slots.Add(slot);
        }
    }

    public void SelectCannon(CannonDataSO data)
    {
        if (cannonManager.IsOwned(data) == false)
            return;

        // 선택된 대포 다시 누르면 닫기
        if (_selectedCannon == data)
        {
            HideUpgradePanel();
            return;
        }

        if (_selectedCannon != data)
        {
            _selectedCannon = data;

            foreach (CannonSlotUI slot in _slots)
            {
                slot.SetSelected(slot.Data == data);
            }

            upgradeUI.Show(data);
        }

        panelSlide.Open();
    }

    // 패널 내리기
    public void HideUpgradePanel()
    {
        // 선택 상태 초기화
        _selectedCannon = null;

        foreach (CannonSlotUI slot in _slots)
        {
            slot.SetSelected(false);
        }

        panelSlide.Close();
    }

    // 환생 후 리셋
    public void ResetUI()
    {
        HideUpgradePanel();

        upgradeUI.ResetUI();
    }
}