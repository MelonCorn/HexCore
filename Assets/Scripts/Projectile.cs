using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Transform visual;                  // 비주얼
    [SerializeField] private SpriteRenderer spriteRenderer;     // 렌더러
    [SerializeField] private float radius = 0.1f;               // 반지름
    [SerializeField] private float lifeTime = 30f;              // 생명주기

    private const float CollisionOffset = 0.001f;               // 튕김 시 떨어뜨리기용 보정

    private HexGridGenerator _grid;

    private Vector2 _localPosition;                             // 위치
    private Vector2 _direction;                                 // 방향

    private double _damage;                                     
    private float _speed;                                       
    private float _elapsedTime;                                 
    private int _generationId;                                  
                                                                
    private bool _isInitialized;                                
    private bool _hasRicocheted;

    // 투사체의 독립적인 능력 데이터
    private ProjectileAbilityData _abilities;

    // 분열 투사체 생성용
    private Projectile _splitPrefab;

    // 충돌 제외 타일
    private HashSet<HexTile> _ignoredTiles;

    private readonly List<HexTile> _candidates = new(16);


    public void Initialize(HexGridGenerator grid, Vector2 direction, double damage, float speed, Color color, ProjectileAbilityData abilities = default, Projectile splitPrefab = null, HexTile ignoredTile = null)
    {
        _grid = grid;

        _localPosition = grid.transform.InverseTransformPoint(transform.position);

        _direction = ((Vector2)grid.transform.InverseTransformDirection(direction)).normalized;

        _damage = damage;
        _speed = speed;
        _elapsedTime = 0f;

        _abilities = abilities;
        _splitPrefab = splitPrefab;

        _hasRicocheted = false;

        _ignoredTiles?.Clear();

        if (ignoredTile != null)
            IgnoreTile(ignoredTile);

        spriteRenderer.color = color;

        _generationId = grid.GenerationId;

        ApplyVisualSize();

        _isInitialized = true;
    }


    private void Update()
    {
        if (_isInitialized == false)
            return;

        if (_grid.IsReady == false || _generationId != _grid.GenerationId)
        {
            Despawn();
            return;
        }

        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= lifeTime)
        {
            Despawn();
            return;
        }

        Move(_speed * Time.deltaTime);
    }


    // 비주얼 크기 설정
    private void ApplyVisualSize()
    {
        float diameter = radius * 2f;

        visual.localScale = new Vector3(diameter, diameter, 1f);
    }


    // 투사체 이동
    private void Move(float distance)
    {
        float remainingDistance = distance;

        while (remainingDistance > 0f)
        {
            Vector2 start = _localPosition;

            Vector2 end = start + _direction * remainingDistance;

            // 충돌 검사
            if (HexCollision.TryCast(_grid, start, end, radius, _candidates, out HexHit hit, _hasRicocheted, _ignoredTiles) == false)
            {
                SetPosition(end);
                return;
            }

            // 충돌 위치로 이동
            SetPosition(hit.Center);

            // 타일 피해 적용
            hit.Tile.TakeDamage(_damage);

            // 남은 이동 거리 계산
            remainingDistance = Mathf.Max(0f, remainingDistance - hit.Distance);

            // 분열
            if (_abilities.Split > 0 && _splitPrefab != null)
            {
                SpawnSplitProjectiles(hit);

                Despawn();
                return;
            }

            // 관통
            if (_abilities.Piercing > 0)
            {
                _abilities.Piercing--;

                IgnoreTile(hit.Tile);

                continue;
            }

            // 튕김
            if (_abilities.Ricochet > 0)
            {
                _abilities.Ricochet--;

                Reflect(hit);

                continue;
            }

            // 남은 능력이 없으면 소멸
            Despawn();
            return;
        }
    }


    // 튕김
    private void Reflect(HexHit hit)
    {
        _hasRicocheted = true;

        _direction = Vector2.Reflect(_direction, hit.Normal).normalized;

        // 접촉면에서 살짝 떨어뜨리기
        SetPosition( hit.Center + hit.Normal * CollisionOffset);
    }


    // 관통 및 분열 충돌 제외
    private void IgnoreTile(HexTile tile)
    {
        _ignoredTiles ??= new HashSet<HexTile>();

        _ignoredTiles.Add(tile);
    }


    // 분열
    private void SpawnSplitProjectiles(HexHit hit)
    {
        int count = _abilities.Split + 1;

        float spreadAngle = 120f;

        Vector2 spawnPosition = hit.Center + hit.Normal * CollisionOffset;

        Vector3 worldPosition = _grid.transform.TransformPoint(spawnPosition);

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);

            float angle = Mathf.Lerp(-spreadAngle * 0.5f, spreadAngle * 0.5f, t);

            Vector2 localDirection = Quaternion.Euler(0f, 0f, angle) * hit.Normal;

            Vector2 worldDirection = _grid.transform.TransformDirection(localDirection);

            Projectile projectile = Instantiate(_splitPrefab, worldPosition, Quaternion.identity);

            projectile.Initialize(_grid,worldDirection, _damage * 0.5, _speed,spriteRenderer.color, ignoredTile: hit.Tile);
        }
    }


    // 위치 설정
    private void SetPosition(Vector2 position)
    {
        _localPosition = position;

        transform.position = _grid.transform.TransformPoint(position);
    }


    // 소멸
    private void Despawn()
    {
        _isInitialized = false;

        Destroy(gameObject);
    }
}