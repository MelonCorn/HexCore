using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;  // 재화매니저
    [SerializeField] private TextMeshProUGUI shardText; // 조각 텍스트
    [SerializeField] private TextMeshProUGUI coreText;  // 코어 텍스트

    private void OnEnable()
    {
        currency.OnShardChanged += UpdateShard;
        currency.OnCoreChanged += UpdateCore;
        

        // 한 번 갱신
        UpdateShard(currency.Shard);
        UpdateCore(currency.Core);
    }

    private void OnDisable()
    {
        currency.OnShardChanged -= UpdateShard;
        currency.OnCoreChanged -= UpdateCore;
    }

    // 조각 갱신
    private void UpdateShard(double shard)
    {
        // 텍스트 갱신
        shardText.text = shard.ToString("N0") + " Shard";
    }


    // 코어 갱신
    private void UpdateCore(int core)
    {
        // 텍스트 갱신
        coreText.text = core.ToString("N0") + " Core";
    }
}