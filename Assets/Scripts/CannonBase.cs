using UnityEngine;
using System;

public abstract class CannonBase : MonoBehaviour
{


    [SerializeField] private CannonDataSO data;             // 대포 데이터

    public CannonDataSO Data => data;

    private CannonUpgradeData _upgradeData;                 // 업글 데이터

    protected HexGridGenerator Grid { get; private set; }   // 그리드 생성기
    protected CoreUpgradeManager CoreUpgrades { get; private set; } // 코어 업글 레벨 조회용


    public double Damage => _upgradeData.GetValue(CannonUpgradeType.Damage);                                // 대미지

    public float AttackInterval => (float)_upgradeData.GetValue(CannonUpgradeType.AttackRate);              // 발사속도

    public float ProjectileSpeed => (float)_upgradeData.GetValue(CannonUpgradeType.ProjectileSpeed);        // 투사체 속도

    protected virtual float CurrentAttackInterval => AttackInterval;


    private float _attackTimer;                             // 발사 타이머

    [Header("비주얼 설정")]
    [SerializeField] private SpriteRenderer[] colorRenderers;

    [Header("조준 설정")]
    [SerializeField] protected Transform barrelPivot;         // 회전 중심
    [SerializeField] protected Transform firePoint;           // 발사 위치

    [SerializeField, Range(0.1f, 1f)]
    private float rotationTimeRatio = 0.8f;     // 회전 완료 시간 비율

    private HexTile _target;                    // 목표 타일
    private int _targetGenerationId;            // 목표 타일의 GenID

    private Quaternion _startRotation;          // 시작 회전값
    private Quaternion _targetRotation;         // 목표 회전값

    private float _rotationElapsed;             // 현재 회전 경과
    private float _rotationDuration;            // 회전 시간




    // 초기화
    public void Initialize(HexGridGenerator grid, CannonUpgradeData upgradeData, CoreUpgradeManager coreUpgradeManager)
    {
        Grid = grid;
        _upgradeData = upgradeData;
        CoreUpgrades = coreUpgradeManager;
        _attackTimer = 0f;
        ApplyColor();
    }

    // 색상 적용
    private void ApplyColor()
    {
        foreach (SpriteRenderer renderer in colorRenderers)
        {
            renderer.color = data.cannonColor;
        }
    }


    protected virtual void Update()
    {
        // 하나라도 아니면 공격 중지
        if (Grid == null || Grid.IsReady == false || Grid.TileCount == 0)
        {
            _attackTimer = 0f;
            return;
        }

        _attackTimer += Time.deltaTime;

        bool isPrepared = PrepareAttack();

        if (_attackTimer >= CurrentAttackInterval && isPrepared)
        {
            _attackTimer = 0f;
            Attack();
        }
    }


    // 새 타겟 설정 시도
    private bool TrySetNewTarget()
    {
        if (TryFindTarget(out _target) == false)
            return false;

        _targetGenerationId = Grid.GenerationId;

        Vector2 direction = _target.transform.position - barrelPivot.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        _startRotation = barrelPivot.rotation;
        _targetRotation = Quaternion.Euler(0f, 0f, angle);

        _rotationElapsed = 0f;

        _rotationDuration = Mathf.Max(0.001f, CurrentAttackInterval * rotationTimeRatio);

        return true;
    }

    // 새 타겟 탐색 시도
    private bool TryFindTarget(out HexTile target)
    {
        switch (data.targetingType)
        {
            case TargetingType.NearestRing: // 가까운 링
                return Grid.TryGetRandomTileInNearestRing(out target);

            case TargetingType.Random:      // 랜덤
                return Grid.TryGetRandomTile(out target);

            default:
                target = null;
                return false;
        }
    }


    // 발사 준비
    private bool PrepareAttack()
    {
        if (_target == null || _target.IsDestroyed || _targetGenerationId != Grid.GenerationId)
        {
            if (TrySetNewTarget() == false)
                return false;
        }

        if (_rotationElapsed >= _rotationDuration)
            return true;

        _rotationElapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(_rotationElapsed / _rotationDuration);

        float t = Mathf.SmoothStep(0f, 1f, progress);

        barrelPivot.rotation = Quaternion.Slerp(_startRotation, _targetRotation, t);

        return progress >= 1f;
    }


    // 발사
    protected abstract void Attack();
}
