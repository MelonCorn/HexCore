using UnityEngine;

public class HexTileTester : MonoBehaviour
{
    [SerializeField] private HexGridGenerator grid;
    [SerializeField] private Vector2Int coordinate = new(1, 0);
    [SerializeField] private float damage = 25f;

    [ContextMenu("TestDamage")]
    private void TestDamage()       // 테스트용 피해 함수
    {
        if (Application.isPlaying == false)
            return;

        if (grid.TryGetTile(coordinate, out HexTile tile) == false)
        {
            Debug.Log("타일이 존재하지 않습니다.");
            return;
        }

        tile.TakeDamage(damage);

        Debug.Log($"남은 체력 : {tile.CurrentHealth}");
    }
}