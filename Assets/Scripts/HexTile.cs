using System;
using UnityEngine;

public class HexTile : MonoBehaviour
{
    public Vector2Int Coordinate { get; private set; }              // 타일 좌표

    public double MaxHealth { get; private set; }                   // 체력
    public double CurrentHealth { get; private set; }               // 현재 체력
    public double ShardReward { get; private set; }                  // 보상

    public bool IsDestroyed => CurrentHealth <= 0;                  // 파괴 여부
    public float HealthRatio => (float)(CurrentHealth / MaxHealth); // 체력 비율

    public event Action<HexTile> OnDestroyed;                       // 파괴 이벤트

    // 타일 초기화 (좌표, 체력, 보상)
    public void Initialize(Vector2Int coordinate, double health, double shardReward)
    {
        Coordinate = coordinate;
        MaxHealth = health;
        CurrentHealth = health;
        ShardReward = shardReward;
    }


    // 피해
    public void TakeDamage(double damage)
    {
        // 파괴되었거나 대미지 0 이하 무시
        if (IsDestroyed || damage <= 0)
            return;

        // 체력 설정
        CurrentHealth = Math.Max(0, CurrentHealth - damage);

        // 체력 변경 후 0 파괴 상태 체크
        if (IsDestroyed)
            Die();
    }

    private void Die()
    {
        // 파괴 이벤트 실행
        OnDestroyed?.Invoke(this);

        // 테스트 즉시 파괴
        Destroy(gameObject);
    }
}
