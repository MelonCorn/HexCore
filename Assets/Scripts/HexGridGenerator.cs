
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine;


public class HexGridGenerator : MonoBehaviour
{
    [Header("육각 프리팹")]
    [SerializeField] private HexTile hexPrefab;                         // 헥스 프리팹

    private readonly Dictionary<Vector2Int, HexTile> _tiles = new();    // 전체 타일 목록

    public int TileCount => _tiles.Count;                               // 타일 수
    private int _nearestRing = 2;                                       // 가장 가까운 링

    [Header("생성 애니메이션 설정")]
    [SerializeField] private float totalSpawnDuration = 1.5f;           // 총 연출 시간
    [SerializeField] private float tileSpawnDuration = 0.25f;           // 타일 연출 시간
    [SerializeField] private float tileSpawnHeight = 0.4f;              // 생성 높이

    // 링 단위
    private class SpawnRing
    {
        public List<HexTile> Tiles;
        public float StartTime;
    }


    [Header("카메라 세팅")]
    [SerializeField] private Camera targetCamera;                       // 조절 카메라
    [SerializeField, Min(0f)] private float cameraPadding = 0.3f;       // 카메라 패딩
    [SerializeField] private Vector3 initialCameraPosition = new Vector3(0f, 0f, -10f); // 초기 위치
    [SerializeField, Min(0.1f)] private float initialCameraSize = 2f;                   // 초기 사이즈

    private float _startCameraSize;                                     // 시작 카메라 사이즈
    private float _targetCameraSize;                                    // 목표 카메라 사이즈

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
        _nearestRing = 2;

        // 그리드 청소
        ClearGrid();

        // 카메라 설정 시작
        StartCameraFit();

        List<SpawnRing> activeRings = new();

        int nextRing = 2;
        float elapsed = 0f;
        float nextRingTime = 0f;

        int ringCount = mapRadius - 1;

        // 링 생성 간격
        float ringSpawnInterval = ringCount > 1
            ? Mathf.Max(0f, totalSpawnDuration - tileSpawnDuration) / (ringCount - 1)
            : 0f;

        // 링 생성
        while (nextRing <= mapRadius || activeRings.Count > 0)
        {
            // 새로운 링 생성
            if (nextRing <= mapRadius && elapsed >= nextRingTime)
            {
                activeRings.Add(new SpawnRing
                {
                    Tiles = CreateRing(nextRing, tileHp, shardReward),
                    StartTime = elapsed
                });

                nextRing++;
                nextRingTime += ringSpawnInterval;
            }

            // 등장 중인 링 연출 갱신
            for (int i = activeRings.Count - 1; i >= 0; i--)
            {
                SpawnRing ring = activeRings[i];

                // 링의 연출 진행도
                float progress = Mathf.Clamp01((elapsed - ring.StartTime) / tileSpawnDuration);

                // 생성 연출 진행도 갱신
                foreach (HexTile tile in ring.Tiles)
                    tile.SetSpawnProgress(progress, tileSpawnHeight);

                // 연출 완료 링 제거
                if (progress >= 1f)
                    activeRings.RemoveAt(i);
            }

            // 카메라 연출 갱신
            UpdateCameraFit(elapsed / totalSpawnDuration);

            yield return null;

            elapsed += Time.deltaTime;
        }

        // 갱신 완료
        UpdateCameraFit(1f);

        IsReady = true;
    }


    // 타일 생성
    private HexTile CreateTile(Vector2Int coord, double hp, double reward)
    {
        HexTile tile = Instantiate(hexPrefab, transform);

        tile.transform.localPosition = HexUtil.ToLocalPosition(coord);

        tile.Initialize(coord, hp, reward);

        tile.OnDestroyed += HandleTileDestroyed;

        _tiles.Add(coord, tile);

        return tile;
    }

    // 링 생성
    private List<HexTile> CreateRing(int ring, double tileHp, double shardReward)
    {
        List<HexTile> tiles = new(ring * 6);

        Vector2Int coord = new(0, -ring);

        for (int direction = 0; direction < 6; direction++)
        {
            for (int step = 0; step < ring; step++)
            {
                HexTile tile = CreateTile(
                    coord, tileHp, shardReward
                );

                tile.BeginSpawn(tileSpawnHeight);

                tiles.Add(tile);

                coord = HexUtil.GetNeighbor(coord, direction);
            }
        }

        return tiles;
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

    // 가장 가까운 링에서 랜덤 타일
    public bool TryGetRandomTileInNearestRing(out HexTile target)
    {
        target = null;

        if (IsReady == false || _tiles.Count == 0)
            return false;

        while (_nearestRing <= MapRadius)
        {
            int candidateCount = 0;
            Vector2Int coord = new(0, -_nearestRing);

            for (int direction = 0; direction < 6; direction++)
            {
                for (int step = 0; step < _nearestRing; step++)
                {
                    if (_tiles.TryGetValue(coord, out HexTile tile) && tile != null && tile.IsDestroyed == false)
                    {
                        candidateCount++;

                        if (UnityEngine.Random.Range(0, candidateCount) == 0)
                            target = tile;
                    }

                    coord = HexUtil.GetNeighbor(coord, direction);
                }
            }

            if (target != null)
                return true;

            _nearestRing++;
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


    // 카메라 사이즈 계산
    private void StartCameraFit()
    {
        if (targetCamera == null)
            return;

        float halfWidth = Mathf.Sqrt(3f) * HexUtil.TileRadius * (MapRadius + 0.5f);

        float halfHeight = HexUtil.TileRadius * (1.5f * MapRadius + 1f);

        float widthSize = (halfWidth + cameraPadding) / targetCamera.aspect;

        float heightSize = halfHeight + cameraPadding;

        _startCameraSize = targetCamera.orthographicSize;
        _targetCameraSize = Mathf.Max(widthSize, heightSize);

        Vector3 position = transform.position;
        position.z = targetCamera.transform.position.z;

        targetCamera.transform.position = position;
    }

    // 카메라 사이즈 보간 갱신
    private void UpdateCameraFit(float progress)
    {
        if (targetCamera == null)
            return;

        targetCamera.orthographicSize = Mathf.SmoothStep(_startCameraSize, _targetCameraSize, Mathf.Clamp01(progress));
    }


    // 환생
    public void ResetGrid()
    {
        IsReady = false;

        GenerationId++;

        ClearGrid();
    }


    // 카메라 초기화
    public void ResetCamera()
    {
        targetCamera.transform.position = initialCameraPosition;
        targetCamera.orthographicSize = initialCameraSize;
    }
}

