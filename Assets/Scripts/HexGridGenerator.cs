
using System.Collections.Generic;
using System.Collections;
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



    public bool IsReady { get; private set; }           // 생성 상태
    public int GenerationId { get; private set; }       // 그리드 ID
    public int MapRadius { get; private set; }          // 맵 반지름



    private void Start()
    {   
    }



    // 그리드 생성
    public IEnumerator GenerateGrid(int mapRadius, double tileHp, double shardReward)
    {
        IsReady = false;
        GenerationId++;
        MapRadius = mapRadius;

        // 카메라 설정
        FitCamera();

        // 그리드 청소
        ClearGrid();

        for (int ring = 2; ring <= mapRadius; ring++)
        {
            Vector2Int coord = new Vector2Int(0, -ring);

            for (int direction = 0; direction < 6; direction++)
            {
                for (int step = 0; step < ring; step++)
                {
                    CreateTile(coord, tileHp, shardReward);

                    coord = HexUtil.GetNeighbor(coord, direction);
                }
            }

            if (ring < mapRadius)
                yield return null;
        }

        IsReady = true;
    }


    // 타일 생성
    private void CreateTile(Vector2Int coord, double hp, double reward)
    {
        HexTile tile = Instantiate(hexPrefab, transform);

        tile.transform.localPosition = HexUtil.ToLocalPosition(coord);

        tile.Initialize(coord, hp, reward);

        tile.OnDestroyed += HandleTileDestroyed;

        _tiles.Add(coord, tile);
    }

    // 그리드 청소
    private void ClearGrid()
    {
        foreach (HexTile tile in _tiles.Values)
        {
            tile.OnDestroyed -= HandleTileDestroyed;

            Destroy(tile.gameObject);
        }

        _tiles.Clear();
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

