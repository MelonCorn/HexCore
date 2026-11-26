using UnityEngine;

public static class HexUtil
{

    public const float TileRadius = 0.5f;                                    // 타일 반지름
    public const float TileHeight = TileRadius * 2f;                         // 타일 높이
    public const float RowSpacing = TileRadius * 1.5f;                       // 행 간격

    public static readonly float Sqrt3 = Mathf.Sqrt(3f);
    public static readonly float TileWidth = Sqrt3 * TileRadius;    // 타일 너비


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


    // 육각형 꼭짓점

    private static readonly Vector2[] Vertices =
    {
        new(TileWidth * 0.5f, -TileRadius * 0.5f),
        new(TileWidth * 0.5f,  TileRadius * 0.5f),
        new(0f, TileRadius),
        new(-TileWidth * 0.5f, TileRadius * 0.5f),
        new(-TileWidth * 0.5f, -TileRadius * 0.5f),
        new(0f, -TileRadius)
    };

    // 법선 방향
    private static readonly Vector2[] Normals =
    {
        new(1f, 0f),                        // 우
        new(0.5f, Sqrt3 * 0.5f),            // 우상
        new(-0.5f, Sqrt3 * 0.5f),           // 좌상
        new(-1f, 0f),                       // 좌
        new(-0.5f, -Sqrt3 * 0.5f),          // 좌하
        new(0.5f, -Sqrt3 * 0.5f)            // 우하
    };

    // 외부 접근용
    public static Vector2 GetVertex(int index)
    {
        return Vertices[index];
    }
    public static Vector2 GetNormal(int index)
    {
        return Normals[index];
    }



    // 논리 좌표 -> 실제 위치로 변환
    public static Vector2 ToLocalPosition(Vector2Int coord)
    {
        float x = TileWidth * (coord.x + coord.y * 0.5f);
        float y = RowSpacing * coord.y;

        return new Vector2(x, y);
    }
    // 실제 위치 -> 논리 좌표 역변환
    public static Vector2Int LocalToHex(Vector2 position)
    {
        float r = position.y / RowSpacing;
        float q = position.x / TileWidth - r * 0.5f;
        float s = -q - r;

        return CubeRound(q, r, s);
    }

    private static Vector2Int CubeRound(float q, float r, float s)
    {
        int roundedQ = Mathf.RoundToInt(q);
        int roundedR = Mathf.RoundToInt(r);
        int roundedS = Mathf.RoundToInt(s);

        float qDiff = Mathf.Abs(roundedQ - q);
        float rDiff = Mathf.Abs(roundedR - r);
        float sDiff = Mathf.Abs(roundedS - s);

        if (qDiff > rDiff && qDiff > sDiff)
            roundedQ = -roundedR - roundedS;
        else if (rDiff > sDiff)
            roundedR = -roundedQ - roundedS;
        else
            roundedS = -roundedQ - roundedR;

        return new Vector2Int(roundedQ, roundedR);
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
