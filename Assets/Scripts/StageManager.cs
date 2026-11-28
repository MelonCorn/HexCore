using System;
using System.Collections;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;

    [Header("맵 세팅")]
    [SerializeField] private int startRadius = 5;               // 시작 반지름
    [SerializeField] private int maxRadius = 50;                // 최대 반지름

    [Header("타일 세팅")]
    [SerializeField] private double baseHealth = 100;           // 기본 체력
    [SerializeField] private double healthMultiplier = 1.15;    // 체력 배율
    [SerializeField] private double baseShardReward = 10;       // 기본 조각
    [SerializeField] private double rewardMultiplier = 1.2;     // 보상 배율

    public int Stage { get; private set; } = 1;                 // 현재 스테이지

    public event Action<int> OnStageChanged;                    // 스테이지 변경 이벤트

    private IEnumerator Start()
    {
        while (true)
        {
            int radius = CalculateMapRadius();

            double health = baseHealth * Math.Pow(healthMultiplier, Stage - 1);

            double reward = baseShardReward * Math.Pow(rewardMultiplier, Stage - 1);

            OnStageChanged?.Invoke(Stage);

            yield return grid.GenerateGrid(radius, health, reward);

            yield return new WaitUntil(
                () => grid.TileCount == 0
            );

            Stage++;
        }
    }

    // 맵 크기 계산
    // 반지름 50에서 클리어 시 다시 5부터
    private int CalculateMapRadius()
    {
        int range = maxRadius - startRadius + 1;

        return startRadius + (Stage - 1) % range;
    }
}