using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Transform visual;               // 비주얼
    [SerializeField] private SpriteRenderer spriteRenderer;  // 렌더러
    [SerializeField] private float radius = 0.1f;       // 반지름
    [SerializeField] private float lifeTime = 30f;      // 생명 주기

    private HexGridGenerator _grid;

    private Vector2 _localPosition;
    private Vector2 _direction;

    private double _damage;
    private float _speed;
    private float _elapsedTime;
    private int _generationId;

    private bool _isInitialized;

    private readonly List<HexTile> _candidates = new(16);

    public void Initialize(HexGridGenerator grid, Vector2 direction, double damage, float speed, Color color)
    {
        _grid = grid;

        _localPosition = grid.transform.InverseTransformPoint(transform.position);

        _direction = ((Vector2)grid.transform.InverseTransformDirection(direction)).normalized;

        _damage = damage;
        _speed = speed;
        _elapsedTime = 0f;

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

    // 이동
    private void Move(float distance)
    {
        Vector2 start = _localPosition;
        Vector2 end = start + _direction * distance;

        // 충돌 판정
        if (HexCollision.TryCast( _grid, start, end, radius, _candidates, out HexHit hit) == true)
        {
            SetPosition(hit.Center);

            hit.Tile.TakeDamage(_damage);

            Despawn();
            return;
        }

        SetPosition(end);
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