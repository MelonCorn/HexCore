using System.Collections.Generic;
using UnityEngine;

public static class HexCollision
{
    // 부동소수점 계산 오차용 보정값
    private const float Epsilon = 0.0001f;

    // 후보 수집
    public static void CollectCandidates(HexGridGenerator grid, Vector2 start, Vector2 end, float radius, List<HexTile> results)
    {
        results.Clear();

        // 타일 중심 탐색할 범위 확장
        float paddingX = radius + HexUtil.TileWidth * 0.5f;
        float paddingY = radius + HexUtil.TileHeight * 0.5f;

        // 확장 범위 포함 AABB 계산
        float minX = Mathf.Min(start.x, end.x) - paddingX;
        float maxX = Mathf.Max(start.x, end.x) + paddingX;
        float minY = Mathf.Min(start.y, end.y) - paddingY;
        float maxY = Mathf.Max(start.y, end.y) + paddingY;

        // Y축 범위를 r좌표 범위로 변환
        float minR = minY / HexUtil.RowSpacing;
        float maxR = maxY / HexUtil.RowSpacing;

        int rStart = Mathf.CeilToInt(minR - Epsilon);
        int rEnd = Mathf.FloorToInt(maxR + Epsilon);

        for (int r = rStart; r <= rEnd; r++)
        {
            // 현재 행의 q 좌표 범위 계산
            float minQ = minX / HexUtil.TileWidth - r * 0.5f;

            float maxQ = maxX / HexUtil.TileWidth - r * 0.5f;

            int qStart = Mathf.CeilToInt(minQ - Epsilon);
            int qEnd = Mathf.FloorToInt(maxQ + Epsilon);

            for (int q = qStart; q <= qEnd; q++)
            {
                Vector2Int coord = new(q, r);

                if (grid.TryGetTile(coord, out HexTile tile))
                    results.Add(tile);
            }
        }
    }



    // 충돌 검사
    public static bool TrySweepHex(Vector2 start, Vector2 end, float radius, Vector2 center, out float hitDistance, out Vector2 hitNormal)
    {
        hitDistance = float.PositiveInfinity;
        hitNormal = Vector2.zero;

        if (radius <= 0f)
            return false;

        // 육각형 중심 기준의 상대 좌표로 변환
        start -= center;
        end -= center;

        // 시작 위치에서 이미 겹쳐 있는지 검사
        if (TryInitialOverlap(start, radius, out hitNormal))
        {
            hitDistance = 0f;
            return true;
        }

        Vector2 movement = end - start;
        float length = movement.magnitude;

        if (length <= 0f)
            return false;

        Vector2 direction = movement / length;

        for (int i = 0; i < 6; i++)
        {
            Vector2 a = HexUtil.GetVertex(i);
            Vector2 b = HexUtil.GetVertex((i + 1) % 6);
            Vector2 normal = HexUtil.GetNormal(i);

            // 면 충돌 검사
            float approach = Vector2.Dot(direction, normal);

            if (approach < 0f)
            {
                float signedDistance =
                    Vector2.Dot(start - a, normal);

                float t = (radius - signedDistance) / approach;

                if (t >= 0f && t <= length && t < hitDistance)
                {
                    Vector2 point =
                        start + direction * t - normal * radius;

                    Vector2 edge = b - a;

                    float projection =
                        Vector2.Dot(point - a, edge)
                        / edge.sqrMagnitude;

                    if (projection >= 0f && projection <= 1f)
                    {
                        hitDistance = t;
                        hitNormal = normal;
                    }
                }
            }

            // 꼭짓점 충돌 검사
            Vector2 offset = start - a;

            float dot = Vector2.Dot(offset, direction);

            float c = offset.sqrMagnitude - radius * radius;

            float discriminant = dot * dot - c;

            if (dot < 0f && discriminant >= 0f)
            {
                float t = -dot - Mathf.Sqrt(discriminant);

                if (t >= 0f && t <= length && t < hitDistance)
                {
                    hitDistance = t;
                    hitNormal =
                        (start + direction * t - a).normalized;
                }
            }
        }

        return !float.IsPositiveInfinity(hitDistance);
    }


    // 타일 겹쳐있는 경우 보조
    private static bool TryInitialOverlap(Vector2 position, float radius, out Vector2 normal)
    {
        float maxSignedDistance = float.NegativeInfinity;
        float closestSqrDistance = float.PositiveInfinity;

        Vector2 faceNormal = Vector2.zero;
        Vector2 closestPoint = Vector2.zero;

        for (int i = 0; i < 6; i++)
        {
            Vector2 a = HexUtil.GetVertex(i);
            Vector2 b = HexUtil.GetVertex((i + 1) % 6);
            Vector2 n = HexUtil.GetNormal(i);

            float signedDistance = Vector2.Dot(position - a, n);

            if (signedDistance > maxSignedDistance)
            {
                maxSignedDistance = signedDistance;
                faceNormal = n;
            }

            Vector2 edge = b - a;

            float t = Mathf.Clamp01(
                Vector2.Dot(position - a, edge) / edge.sqrMagnitude
            );

            Vector2 point = a + edge * t;
            float sqrDistance = (position - point).sqrMagnitude;

            if (sqrDistance < closestSqrDistance)
            {
                closestSqrDistance = sqrDistance;
                closestPoint = point;
            }
        }

        // 투사체 중심이 육각형 내부면
        if (maxSignedDistance <= 0f)
        {
            normal = faceNormal;
            return true;
        }

        // 투사체 가장자리가 육각형이랑 겹치면
        if (closestSqrDistance <= radius * radius)
        {
            normal = (position - closestPoint).normalized;
            return true;
        }

        normal = Vector2.zero;
        return false;
    }


    // 충돌 거리 가장 짧은 타일 반환
    public static bool TryCast(HexGridGenerator grid, Vector2 start, Vector2 end, float radius, List<HexTile> candidates, out HexHit hit ,bool ignore = false, HashSet<HexTile> ignoredTiles = null)
    {
        hit = default;

        // 충돌 후보 수집 단계
        CollectCandidates(grid, start, end, radius, candidates);

        // 후보 없으면
        if (candidates.Count == 0)
            return false;

        // 방향
        Vector2 direction = (end - start).normalized;

        // 가장 가까운 거리
        float closestDistance = float.PositiveInfinity;

        // 충돌 여부 판정이랑 계산
        foreach (HexTile tile in candidates)
        {
            // 타일 null이거나 파괴된 상태면 통과
            if (tile == null || tile.IsDestroyed)
                continue;

            // 이미 관통한 타일 제외
            if (ignoredTiles != null && ignoredTiles.Contains(tile) == true)
                continue;

            // 논리좌표를 실제 좌표로
            Vector2 center = HexUtil.ToLocalPosition(tile.Coordinate);

            
            if (TrySweepHex(start, end, radius, center, out float distance, out Vector2 normal) == false)
                continue;

            // 튕김 이후 타일에서 멀어지는 접촉은 무시
            if (ignore && distance <= Epsilon && Vector2.Dot(direction, normal) >= 0f)
                continue;

            // 가장 가까운 충돌만 저장
            if (distance >= closestDistance)
                continue;

            // 가장 가까운 거리 갱신
            closestDistance = distance;

            // 충돌 시 투사체 위치 = 시작 위치 + 충돌 방향으로 이동한 충돌 거리
            Vector2 hitCenter = start + direction * distance;

            hit = new HexHit
            {
                Tile = tile,
                Center = hitCenter,
                Point = hitCenter - normal * radius,
                Normal = normal,
                Distance = distance
            };
        }

        return hit.Tile != null;
    }
}