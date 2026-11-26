using UnityEngine;

public class BasicCannon : CannonBase
{
    [SerializeField] private Transform barrelPivot;     // 포구
    [SerializeField] private Transform firePoint;       // 발사 위치

    protected override void Attack()
    {
        // 랜덤타일 존재하면 가져오기
        if (Grid.TryGetRandomTile(out HexTile target) == false)
            return;

        // 방향 = 표적타일
        Vector2 direction = target.transform.position - barrelPivot.position;

        // 즉시 회전
        barrelPivot.up = direction.normalized;

        // 나중에 투사체 생성

        // 테스트용
        Debug.DrawRay(
            firePoint.position,
            barrelPivot.up * 20f,
            Color.red,
            AttackInterval
        );
    }
}
