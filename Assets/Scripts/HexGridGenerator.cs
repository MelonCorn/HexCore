
using UnityEngine;

public class HexGridGenerator : MonoBehaviour
{
    [Header("그리드 세팅")]
    [SerializeField] private GameObject hexPrefab;                      // 헥스 프리팹
    [SerializeField, Min(1)] private int mapRadius = 3;                 // 맵 반지름
    private const float TileRadius = 0.5f;                              // 타일 반지름

    [Header("카메라 세팅")]
    [SerializeField] private Camera targetCamera;                       // 조절 카메라
    [SerializeField, Min(0f)] private float cameraPadding = 0.3f;       // 카메라 패딩

    private void Start()
    {
        GenerateGrid();      // 그리드 생성
        FitCamera();         // 카메라 조절
    }



    // 그리드 생성
    private void GenerateGrid()
    {
        for (int q = -mapRadius; q <= mapRadius; q++)
        {
            for (int r = -mapRadius; r <= mapRadius; r++)
            {
                int distance = GetHexDistance(q, r);

                // 중앙 대포 공간 및 맵 외부 제외
                if (distance == 0 || distance > mapRadius)
                    continue;

                GameObject tile = Instantiate(hexPrefab, transform);

                tile.transform.localPosition = HexToWorld(q, r);

                tile.name = $"Hex ({q}, {r})";
            }
        }
    }

    // Axial 좌표 -> Unity 공간 좌표 변환
    private Vector2 HexToWorld(int q, int r)
    {
        float x = Mathf.Sqrt(3f) * TileRadius * (q + r * 0.5f);

        float y = 1.5f * TileRadius * r;

        return new Vector2(x, y);
    }

    // 원점에서 육각형 Grid 거리
    private int GetHexDistance(int q, int r)
    {
        return Mathf.Max(
            Mathf.Abs(q),
            Mathf.Abs(r),
            Mathf.Abs(q + r)
        );
    }

    // 맵 다 들어오도록 카메라 조절
    private void FitCamera()
    {
        if (targetCamera == null)
            return;

        float halfWidth = Mathf.Sqrt(3f)
                          * TileRadius
                          * (mapRadius + 0.5f);

        float halfHeight = TileRadius
                           * (1.5f * mapRadius + 1f);

        float widthSize = (halfWidth + cameraPadding) / targetCamera.aspect;

        float heightSize = halfHeight + cameraPadding;

        targetCamera.orthographicSize = Mathf.Max(widthSize, heightSize);

        Vector3 position = transform.position;
        position.z = targetCamera.transform.position.z;

        targetCamera.transform.position = position;
    }
}

