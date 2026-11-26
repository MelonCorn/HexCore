using UnityEngine;

public class CannonManager : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;
    [SerializeField] private CannonBase basicCannonPrefab;

    private void Start()
    {
        // 기본 대포 생성
        SpawnCannon(basicCannonPrefab);
    }


    // 대포 생성
    private void SpawnCannon(CannonBase prefab)
    {
        CannonBase cannon = Instantiate(prefab, transform);

        cannon.transform.localPosition = Vector3.zero;
        cannon.Initialize(grid);
    }
}