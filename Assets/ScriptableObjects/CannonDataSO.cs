using UnityEngine;

public enum TargetingType
{
    NearestRing,
    Random
}


[CreateAssetMenu(menuName = "Scriptable Objects/Cannon Data")]
public class CannonDataSO : ScriptableObject
{
    public string cannonName;               // 이름

    public TargetingType targetingType;     // 타게팅 타입

    public double baseDamage = 10;          // 기본 피해
    public float baseAttackInterval = 1f;   // 기본 공격 간격
    public float baseProjectileSpeed = 8f;  // 투사체 기본 이동 속도
    public double purchaseCost;             // 가격

    public Sprite icon;                     // 아이콘
}
