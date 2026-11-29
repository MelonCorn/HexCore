using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CannonManager : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private CannonUpgradeManager upgradeManager;
    [SerializeField] private CoreUpgradeManager coreUpgradeManager;
    [SerializeField] private CannonUpgradeUI upgradeUI;         // 테스트용 임시

    [Header("대포 프리팹")]
    [SerializeField] private List<CannonBase> cannonPrefabs = new();



    private readonly List<CannonBase> _ownedCannons = new();        // 보유 대포

    public event Action<CannonDataSO> OnCannonPurchased;            // 대포 구매 이벤트


    public IReadOnlyList<CannonBase> CannonPrefabs => cannonPrefabs;

    private void Start()
    {
        SpawnBasicCannon();
    }

    // 기본 대포 생성
    public void SpawnBasicCannon()
    {
        CannonBase prefab = cannonPrefabs.Find(cannon => cannon.Data.slotOrder == 1);

        if (prefab == null)
        {
            Debug.LogError("기본 대포 찾을 수 없음");
            return;
        }

        if (IsOwned(prefab.Data) == true)
            return;

        SpawnCannon(prefab);
    }


    // 대포 생성
    private void SpawnCannon(CannonBase prefab)
    {
        CannonBase cannon = Instantiate(prefab, transform);

        CannonUpgradeData upgradeData = upgradeManager.Register(cannon.Data);

        cannon.transform.localPosition = Vector3.zero;

        cannon.Initialize(grid, upgradeData, coreUpgradeManager);

        _ownedCannons.Add(cannon);

        ArrangeCannons();

        OnCannonPurchased?.Invoke(cannon.Data);

        // 테스트용 강화 UI
        upgradeUI.Show(cannon.Data);
    }

    // 대포 배치
    private void ArrangeCannons()
    {
        _ownedCannons.Sort((a, b) => a.Data.slotOrder.CompareTo(b.Data.slotOrder));

        int count = _ownedCannons.Count;

        for (int i = 0; i < count; i++)
        {
            CannonBase cannon = _ownedCannons[i];

            float scale = (float)(i + 1) / count;

            cannon.transform.localScale = new Vector3(scale, scale, 1f);

            SortingGroup sortingGroup = cannon.GetComponent<SortingGroup>();

            if (sortingGroup != null)
                sortingGroup.sortingOrder = count - 1 - i;
        }
    }


    // 대포 구매 시도
    public bool TryPurchase(CannonDataSO data)
    {
        if (data == null || IsOwned(data) == true)
            return false;

        CannonBase prefab = cannonPrefabs.Find(cannon => cannon.Data == data);

        if (prefab == null)
            return false;

        double cost = data.purchaseCost;

        if (cost < 0 || double.IsFinite(cost) == false)
            return false;

        if (cost > 0 && currency.TrySpendShard(cost) == false)
            return false;

        SoundManager.Instance.PlayPurchase();

        SpawnCannon(prefab);

        return true;
    }


    // 대포 보유 여부 확인
    public bool IsOwned(CannonDataSO data)
    {
        foreach (CannonBase cannon in _ownedCannons)
        {
            if (cannon.Data == data)
                return true;
        }

        return false;
    }



    // 대포 정리
    public void ClearCannons()
    {
        foreach (CannonBase cannon in _ownedCannons)
        {
            cannon.gameObject.SetActive(false);

            Destroy(cannon.gameObject);
        }

        _ownedCannons.Clear();
    }
}