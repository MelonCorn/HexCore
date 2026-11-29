using UnityEngine;

public class ProjectileCannon : CannonBase
{
    [SerializeField] private Projectile projectilePrefab;   // 투사체 프리팹

    protected override void Attack()
    {
        // 투사체 생성 나중에 풀링
        Projectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // 투사체 초기화
        projectile.Initialize(Grid, barrelPivot.up, Damage, ProjectileSpeed, Data.projectileRadius, Data.cannonColor, CoreUpgrades.GetAbilityData(Data), projectilePrefab);
    }
}
