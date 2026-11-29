using System.Collections.Generic;
using UnityEngine;

public enum TargetingType
{
    NearestRing,            // 가까운 링
    Random                  // 완전 랜덤
}
public enum CannonUpgradeType
{
    Damage,                 // 대미지
    AttackRate,             // 발사속도
    ProjectileSpeed,        // 투사체속도 
    ExplosionRadius,        // 폭발범위
}
public enum UpgradeGrowthType
{   
    Add,                    // 고정수치
    Multi                   // 배율
}

public enum CoreUpgradeType
{
    Ricochet,           // 도탄
    Split,              // 분열
    Piercing            // 관통
}
public struct ProjectileAbilityData
{
    public int Ricochet;
    public int Split;
    public int Piercing;
}

[CreateAssetMenu(menuName = "Scriptable Objects/Cannon Data")]
public class CannonDataSO : ScriptableObject
{
    public string cannonName;               // 이름

    public TargetingType targetingType;     // 타게팅 타입

    [Min(0.01f)]
    public float projectileRadius = 0.1f;   // 투사체 반지름

    public double purchaseCost;             // 가격

    [Min(1)]
    public int slotOrder = 1;               // 대포 정렬 순서

    public Sprite icon;                     // 아이콘

    [Header("색상")]
    public Color cannonColor = Color.white;

    [Header("발사효과음")]
    public SoundData fireSound;

    [Header("조각 업그레이드 목록")]
    public List<CannonUpgradeDef> shardUpgrades = new();

    [Header("코어 업그레이드 목록")]
    public List<CoreUpgradeDef> coreUpgrades = new();
}
