using System;
using UnityEngine;

public class HexTile : MonoBehaviour
{

    [Header("Health Colors")]
    [SerializeField]
    private Color[] healthColors;

    public Vector2Int Coordinate { get; private set; }              // 타일 좌표

    public double MaxHealth { get; private set; }                   // 체력
    public double CurrentHealth { get; private set; }               // 현재 체력
    public double ShardReward { get; private set; }                  // 보상

    public bool IsDestroyed => CurrentHealth <= 0;                  // 파괴 여부
    public float HealthRatio => (float)(CurrentHealth / MaxHealth); // 체력 비율

    public event Action<HexTile> OnDestroyed;                       // 파괴 이벤트



    // 생성 연출용
    private Vector3 _spawnBasePosition;     // 스폰 위치
    private Color _spawnBaseColor;          // 스폰 색상
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // 타일 초기화 (좌표, 체력, 보상)
    public void Initialize(Vector2Int coordinate, double health, double shardReward)
    {
        Coordinate = coordinate;
        MaxHealth = health;
        CurrentHealth = health;
        ShardReward = shardReward;
    }


    // 피해
    public void TakeDamage(double damage)
    {
        // 파괴되었거나 대미지 0 이하 무시
        if (IsDestroyed || damage <= 0)
            return;

        // 체력 설정
        CurrentHealth = Math.Max(0, CurrentHealth - damage);

        // 색상 설정
        UpdateHealthColor();

        if (CurrentHealth <= 0)
        {
            SoundManager.Instance.PlayTileDestroy();

            // 체력 변경 후 0 파괴 상태 체크
            if (IsDestroyed)
                Die();
        }
        else
        {
            SoundManager.Instance.PlayTileHit();
        }
    }

    private void Die()
    {
        // 파괴 이벤트 실행
        OnDestroyed?.Invoke(this);

        // 테스트 즉시 파괴
        Destroy(gameObject);
    }


    // 스폰 시작
    public void BeginSpawn(float height)
    {
        _spawnBasePosition = _spriteRenderer.transform.localPosition;

        _spawnBaseColor = _spriteRenderer.color;

        SetSpawnProgress(0f, height);
    }

    public void SetSpawnProgress(float progress, float height)
    {
        progress = Mathf.Clamp01(progress);

        float t = 1f - Mathf.Pow(1f - progress, 3f);

        _spriteRenderer.transform.localPosition = _spawnBasePosition + Vector3.up * (height * (1f - t));

        Color color = _spawnBaseColor;
        color.a *= t;

        _spriteRenderer.color = color;
    }

    // 색상 갱신
    private void UpdateHealthColor()
    {
        if (healthColors.Length == 0 || MaxHealth <= 0)
            return;

        float ratio = Mathf.Clamp01((float)(CurrentHealth / MaxHealth));

        int index = Mathf.Clamp(Mathf.FloorToInt((1f - ratio) * healthColors.Length), 0, healthColors.Length - 1);

        Color color = healthColors[index];

        color.a = _spriteRenderer.color.a;

        _spriteRenderer.color = color;
    }
}
