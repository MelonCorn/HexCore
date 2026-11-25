using UnityEngine;

public class HexTile : MonoBehaviour
{
    public Vector2Int Coordinate { get; private set; }      // 타일 좌표

    // 타일 좌표 초기화
    public void Initialize(Vector2Int coordinate)
    {
        Coordinate = coordinate;
    }
}
