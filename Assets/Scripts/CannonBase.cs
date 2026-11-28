using UnityEngine;

public abstract class CannonBase : MonoBehaviour
{
    [SerializeField] private CannonDataSO data;             // 대포 데이터

    protected HexGridGenerator Grid { get; private set; }   // 그리드 생성기

    public double Damage { get; private set; }              // 대미지
    public float AttackInterval { get; private set; }       // 발사 간격
    public float ProjectileSpeed { get; private set; }      // 투사체 속도

    private float _attackTimer;                             // 타이머

    // 초기화
    public void Initialize(HexGridGenerator grid)
    {
        Grid = grid;

        Damage = data.baseDamage;
        AttackInterval = data.baseAttackInterval;
        ProjectileSpeed = data.baseProjectileSpeed;
        _attackTimer = 0f;
    }

    protected virtual void Update()
    {
        if (Grid == null || Grid.IsReady == false || Grid.TileCount == 0)
            return;

        _attackTimer += Time.deltaTime;

        if (_attackTimer >= AttackInterval)
        {
            _attackTimer = 0f;
            Attack();
        }
    }

    // 발사
    protected abstract void Attack();
}
