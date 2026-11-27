using System.Collections.Generic;
using UnityEngine;

public class HexCollisionTester : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;

    [Header("피해 테스트")]
    [SerializeField] private Vector2Int damageCoordinate = new(2, 0);
    [SerializeField] private float damage = 25f;
    [SerializeField] private bool autoDamage;
    [SerializeField] private float damageInterval = 1f;

    [Header("충돌 테스트")]
    [SerializeField] private Vector2 castStart = Vector2.zero;
    [SerializeField] private Vector2 castEnd = new(5f, 0f);
    [SerializeField] private float castRadius = 0.1f;
    [SerializeField] private bool livePreview = true;

    private readonly List<HexTile> _candidates = new(32);

    private float _damageTimer;

    private void Update()
    {
        if (grid == null)
            return;

        if (autoDamage)
        {
            _damageTimer += Time.deltaTime;

            if (_damageTimer >= Mathf.Max(0.01f, damageInterval))
            {
                _damageTimer = 0f;
                TestDamage();
            }
        }
        else
        {
            _damageTimer = 0f;
        }

        if (livePreview)
            CheckCollision(false, 0f);
    }

    [ContextMenu("Test Damage")]
    private void TestDamage()
    {
        if (!Application.isPlaying || grid == null)
            return;

        if (!grid.TryGetTile(damageCoordinate, out HexTile tile))
        {
            Debug.Log($"타일 없음 : {damageCoordinate}");
            return;
        }

        double previousHealth = tile.CurrentHealth;

        tile.TakeDamage(damage);

        Debug.Log(
            $"타일 : {damageCoordinate}, " +
            $"체력 : {previousHealth} -> {tile.CurrentHealth}"
        );
    }

    [ContextMenu("Test Hex Cast")]
    private void TestHexCast()
    {
        if (!Application.isPlaying || grid == null)
            return;

        CheckCollision(true, 5f);
    }

    private void CheckCollision(bool showLog, float duration)
    {
        bool isHit = HexCollision.TryCast(
            grid,
            castStart,
            castEnd,
            castRadius,
            _candidates,
            out HexHit hit
        );

        Transform gridTransform = grid.transform;

        Vector3 worldStart =
            gridTransform.TransformPoint(castStart);

        Vector3 worldEnd =
            gridTransform.TransformPoint(castEnd);

        // 전체 이동 예정 경로
        Debug.DrawLine(
            worldStart,
            worldEnd,
            Color.yellow,
            duration
        );

        if (!isHit)
        {
            if (showLog)
                Debug.Log("충돌 없음");

            return;
        }

        Vector3 worldCenter = gridTransform.TransformPoint(hit.Center);

        Vector3 worldPoint = gridTransform.TransformPoint(hit.Point);

        Vector3 worldNormal = gridTransform.TransformDirection(hit.Normal);

        // 실제 이동 가능한 경로
        Debug.DrawLine(
            worldStart,
            worldCenter,
            Color.red,
            duration
        );

        // 접촉 지점 및 법선
        Debug.DrawRay(
            worldPoint,
            worldNormal * 0.5f,
            Color.green,
            duration
        );

        // 반사 방향
        Vector2 direction = (castEnd - castStart).normalized;

        Vector2 reflectedDirection =
            Vector2.Reflect(direction, hit.Normal);

        Debug.DrawRay(
            worldCenter,
            gridTransform.TransformDirection(reflectedDirection) * 2f,
            Color.cyan,
            duration
        );
    }
}