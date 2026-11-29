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

    private readonly List<CannonSlotUI> _slots = new();

    private CannonDataSO _selectedCannon;

    private void Start()
    {
        CreateSlots();

        SelectBasicCannon();
    }

    private void OnEnable()
    {
        cannonManager.OnCannonPurchased += Purchased;
    }

    private void OnDisable()
    {
        cannonManager.OnCannonPurchased -= Purchased;
    }

    private void Purchased(CannonDataSO data)
    {
        if (data.slotOrder == 1)
            SelectBasicCannon();
    }

    private void SelectBasicCannon()
    {
        CannonSlotUI slot = _slots.Find(slot => slot.Data.slotOrder == 1);

        if (slot != null)
            SelectCannon(slot.Data);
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
        if (!cannonManager.IsOwned(data))
            return;

        if (_selectedCannon == data)
            return;

        _selectedCannon = data;

        foreach (CannonSlotUI slot in _slots)
        {
            slot.SetSelected(slot.Data == data);
        }

        upgradeUI.Show(data);
    }
}