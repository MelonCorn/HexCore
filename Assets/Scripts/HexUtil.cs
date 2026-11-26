using UnityEngine;

public static class HexUtil
{

    public const float TileRadius = 0.5f;                                    // 타일 반지름
    public const float TileHeight = TileRadius * 2f;                         // 타일 높이
    public const float RowSpacing = TileRadius * 1.5f;                       // 행 간격

    public static readonly float TileWidth = Mathf.Sqrt(3f) * TileRadius;    // 타일 너비


    // 육각형 인접 여섯 방향
    private static readonly Vector2Int[] Directions =
    {
            new(1, 0),                  // 0 우
            new(0, 1),                  // 1 우상
            new(-1, 1),                 // 2 좌상
            new(-1, 0),                 // 3 좌
            new(0, -1),                 // 4 좌하
            new(1, -1)                  // 5 우하
        };


    // 논리 좌표 -> 실제 위치로 변환
    public static Vector2 ToLocalPosition(Vector2Int coord, float radius)
    {
        float x = TileWidth * (coord.x + coord.y * 0.5f);
        float y = RowSpacing * coord.y;

        return new Vector2(x, y);
    }

    // 두 타일 사이 거리
    public static int Distance(Vector2Int a, Vector2Int b)
    {
        int q = a.x - b.x;
        int r = a.y - b.y;
        int s = -q - r;

        return Mathf.Max(
            Mathf.Abs(q),
            Mathf.Abs(r),
            Mathf.Abs(s)
        );
    }

    // 인접 좌표
    public static Vector2Int GetNeighbor(
        Vector2Int coord, int direction)
    {
        return coord + Directions[direction];
    }
}
