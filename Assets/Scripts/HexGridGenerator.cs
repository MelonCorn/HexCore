
using System.Collections.Generic;
using System;
using UnityEngine;


public class HexGridGenerator : MonoBehaviour
{
    [Header("그리드 세팅")]
    [SerializeField] private HexTile hexPrefab;                         // 헥스 프리팹
    [SerializeField, Min(1)] private int mapRadius = 3;                 // 맵 반지름
    private const int CoreRadius = 1;                                   // 중앙 대포용 공간

    private readonly Dictionary<Vector2Int, HexTile> _tiles = new();    // 전체 타일 목록

    public int TileCount => _tiles.Count;                               // 타일 수



    [Header("카메라 세팅")]
    [SerializeField] private Camera targetCamera;                       // 조절 카메라
    [SerializeField, Min(0f)] private float cameraPadding = 0.3f;       // 카메라 패딩

    public event Action<HexTile> OnTileDestroyed;                       // 타일 파괴 이벤트

    private void Start()
    {   
        //GenerateGrid();      // 그리드 생성
        //FitCamera();         // 카메라 조절


        Debug.Log($"전체 타일 개수: {TileCount}");

        Vector2Int coord = new(1, 0);

        foreach (HexTile tile in GetNeighbors(coord))
        {
            Debug.Log($"인접한 타일: {tile.Coordinate}");
        }
    }



    // 그리드 생성
    public void GenerateGrid(int mapRadius, double tileHp, double shardReward)
    {
        for (int q = -mapRadius; q <= mapRadius; q++)
        {
            for (int r = -mapRadius; r <= mapRadius; r++)
            {
                Vector2Int coord = new(q, r);

                int distance = HexUtil.Distance(Vector2Int.zero, coord);

                // 중앙쪽 비우기
                if (distance <= CoreRadius || distance > mapRadius)
                    continue;

                HexTile tile = Instantiate(hexPrefab, transform);

                tile.transform.localPosition = HexUtil.ToLocalPosition(coord);

                tile.name = $"Hex ({q}, {r})";

                tile.Initialize(coord, tileHp, shardReward);

                tile.OnDestroyed += HandleTileDestroyed;

                _tiles.Add(coord, tile);
            }
        }
    }

    // 월드 좌표 역변환
    public Vector2Int WorldToHex(Vector2 worldPosition)
    {
        //월드 좌표 -> 현재 오브젝트 기준 로컬 좌표로
        Vector2 localPosition = transform.InverseTransformPoint(worldPosition);

        return HexUtil.LocalToHex(localPosition);
    }

    // 좌표 타일 존재 여부 확인
    public bool TryGetTile(Vector2Int coord, out HexTile tile)
    {
        return _tiles.TryGetValue(coord, out tile);
    }

    // 랜덤 타일 반환
    public bool TryGetRandomTile(out HexTile tile)
    {
        tile = null;

        if (_tiles.Count == 0)
            return false;

        int index = UnityEngine.Random.Range(0, _tiles.Count);

        foreach (HexTile candidate in _tiles.Values)
        {
            if (index-- == 0)
            {
                tile = candidate;
                return true;
            }
        }

        return false;
    }

    public IEnumerable<HexTile> GetNeighbors(Vector2Int coord)
    {
        for (int i = 0; i < 6; i++)
        {
            Vector2Int neighbor = HexUtil.GetNeighbor(coord, i);

            if (_tiles.TryGetValue(neighbor, out HexTile tile))
            {
                yield return tile;
            }
        }
    }


    // 타일 파괴 이벤트 구독용
    private void HandleTileDestroyed(HexTile tile)
    {
        // 파괴 시 이벤트 구독 해제
        tile.OnDestroyed -= HandleTileDestroyed;

        // 타일 목록에거 제거
        if (_tiles.Remove(tile.Coordinate) == true)
        {
            // 타일 파괴 이벤트
            OnTileDestroyed?.Invoke(tile);
        }

        Debug.Log($"남은 타일 : {_tiles.Count}");
    }


    // 맵 다 들어오도록 카메라 조절
    private void FitCamera()
    {
        if (targetCamera == null)
            return;

        float halfWidth = Mathf.Sqrt(3f)
                          * HexUtil.TileRadius
                          * (mapRadius + 0.5f);

        float halfHeight = HexUtil.TileRadius
                           * (1.5f * mapRadius + 1f);

        float widthSize = (halfWidth + cameraPadding) / targetCamera.aspect;

        float heightSize = halfHeight + cameraPadding;

        targetCamera.orthographicSize = Mathf.Max(widthSize, heightSize);

        Vector3 position = transform.position;
        position.z = targetCamera.transform.position.z;

        targetCamera.transform.position = position;
    }
}

