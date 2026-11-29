using System;

[Serializable]
public class CannonUpgradeDef
{
    public CannonUpgradeType type;          // 업글 타입

    public double baseValue;                // 기본 능력치

    public UpgradeGrowthType growthType;    // 증가타입
    public double growthValue;              // 증가값

    public double baseCost;                 // 기본 비용
    public double costMultiplier = 1.3;     // 비용 배율

    // 0이면 최대 레벨 제한 없음
    public int maxLevel;                    // 최대레벨
}