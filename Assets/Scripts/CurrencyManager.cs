using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;

    public double Shard { get; private set; }       // 조각 (일반 재화)
    public int Core { get; private set; }           // 코어 (환생 재화)

    public event Action<double> OnShardChanged;     // 조각 변화 이벤트
        
    public event Action<int> OnCoreChanged;         // 코어 변화 이벤트

    private void OnEnable()
    {
        grid.OnTileDestroyed += TileDestroyed;
    }

    private void OnDisable()
    {
        grid.OnTileDestroyed -= TileDestroyed;
    }

    // 타일 파괴 이벤트 구독용
    private void TileDestroyed(HexTile tile)
    {
        // 조각 추가
        AddShard(tile.ShardReward);
    }

    // 조각 추가
    public void AddShard(double amount)
    {
        if (amount <= 0 ||
            double.IsFinite(amount) == false)
            return;

        double result = Shard + amount;

        if (double.IsFinite(result) == false)
            return;

        Shard = result;

        OnShardChanged?.Invoke(Shard);
    }

    // 조각 소모 시도
    public bool TrySpendShard(double amount)
    {
        if (amount < 0 ||
            double.IsFinite(amount) == false ||
            Shard < amount)
            return false;

        Shard -= amount;

        OnShardChanged?.Invoke(Shard);

        return true;
    }

    // 조각 리셋 (환생용)
    public void ResetShard()
    {
        Shard = 0;

        OnShardChanged?.Invoke(Shard);
    }



    // 코어 추가
    public void AddCore(int amount)
    {
        if (amount <= 0)
            return;

        Core += amount;

        OnCoreChanged?.Invoke(Core);
    }

    // 코어 소모 시도
    public bool TrySpendCore(int amount)
    {
        if (amount <= 0 || Core < amount)
            return false;

        Core -= amount;

        OnCoreChanged?.Invoke(Core);

        return true;
    }

}