using UnityEngine;

public class ProjectileCannon : CannonBase
{
    [SerializeField] private Projectile projectilePrefab;   // 투사체 프리팹

    protected override void Attack()
    {
        // 투사체 생성
        Projectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // 투사체 초기화
        projectile.Initialize(Grid, barrelPivot.up, Damage, ProjectileSpeed, Data.projectileRadius, Data.cannonColor, CoreUpgrades.GetAbilityData(Data), projectilePrefab);

        // 발사 효과음
        SoundManager.Instance.PlaySFX(Data.fireSound);
    }
}
