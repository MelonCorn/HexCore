using UnityEngine;
using UnityEngine.UIElements;

public class BasicCannon : CannonBase
{
    [SerializeField] private Transform barrelPivot;         // 포구
    [SerializeField] private Transform firePoint;           // 발사 위치
    [SerializeField] private Projectile projectilePrefab;   // 투사체 프리팹

    protected override void Attack()
    {
        // 랜덤타일 존재하면 가져오기
        if (Grid.TryGetRandomTile(out HexTile target) == false)
            return;

        // 방향 = 표적타일
        Vector2 direction = target.transform.position - barrelPivot.position;

        // 즉시 회전
        barrelPivot.up = direction.normalized;

        // 투사체 생성 나중에 풀링
        Projectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // 투사체 초기화
        projectile.Initialize(Grid, barrelPivot.up, Damage, ProjectileSpeed);
    }
}
