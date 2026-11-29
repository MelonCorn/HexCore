using UnityEngine;

public class CannonManager : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;
    [SerializeField] private CannonUpgradeManager upgradeManager;
    [SerializeField] private CannonBase basicCannonPrefab;
    [SerializeField] private CannonUpgradeUI upgradeUI;         // 테스트용 임시
    private void Start()
    {
        // 기본 대포 생성
        SpawnCannon(basicCannonPrefab);
    }


    // 대포 생성
    private void SpawnCannon(CannonBase prefab)
    {
        CannonBase cannon = Instantiate(prefab, transform);

        CannonUpgradeData upgradeData = upgradeManager.Register(cannon.Data);

        cannon.transform.localPosition = Vector3.zero;

        cannon.Initialize(grid, upgradeData);

        // 테스트용 강화 UI
        upgradeUI.Show(cannon.Data);
    }
}