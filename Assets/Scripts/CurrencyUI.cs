using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;  // 재화매니저
    [SerializeField] private TextMeshProUGUI shardText; // 조각 텍스트

    private void OnEnable()
    {
        currency.OnShardChanged += UpdateShard;

        // 한 번 갱신
        UpdateShard(currency.Shard);
    }

    private void OnDisable()
    {
        currency.OnShardChanged -= UpdateShard;
    }

    // 조각 갱신
    private void UpdateShard(double shard)
    {
        // 텍스트 갱신
        shardText.text = shard.ToString("N0");
    }
}