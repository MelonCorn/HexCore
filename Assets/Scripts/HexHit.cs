using UnityEngine;

public struct HexHit
{
    public HexTile Tile;        // 충돌 타일
    public Vector2 Center;      // 충돌 순간 투사체 중심
    public Vector2 Point;       // 접촉 지점
    public Vector2 Normal;      // 충돌면 법선 방향
    public float Distance;      // 충돌할 때까지 이동거리
}