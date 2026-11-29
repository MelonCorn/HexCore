using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShardUpgradeItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private TextMeshProUGUI costText;

    [SerializeField] private Button upgradeButton;
    [SerializeField] private Image upgradeImage;

    private CannonDataSO _cannonData;
    private CannonUpgradeData _upgradeData;
    private CannonUpgradeManager _upgradeManager;
    private CurrencyManager _currency;

    private CannonUpgradeType _type;

    private void Awake()
    {
        upgradeButton.interactable = false;
    }

    public void Initialize(CannonDataSO cannonData, CannonUpgradeData upgradeData, CannonUpgradeDef definition, CannonUpgradeManager upgradeManager, CurrencyManager currency)
    {
        _cannonData = cannonData;
        _upgradeData = upgradeData;
        _upgradeManager = upgradeManager;
        _currency = currency;

        _type = definition.type;

        nameText.text = _type.ToString();

        upgradeImage.color = cannonData.cannonColor;

        upgradeButton.onClick.AddListener(OnUpgradeClicked);

        Refresh();
    }

    // 업글 클릭
    private void OnUpgradeClicked()
    {
        _upgradeManager.TryUpgrade(_cannonData, _type);
    }

    // 갱신
    public void Refresh()
    {
        int level = _upgradeData.GetLevel(_type) + 1;
        int maxLevel = _upgradeData.GetMaxLevel(_type);
        double value = _upgradeData.GetValue(_type);

        // 레벨
        levelText.text = maxLevel > 0
            ? $"Lv. {level} / {maxLevel + 1}"
            : $"Lv. {level}";

        // 최대레벨
        if (_upgradeData.IsMaxLevel(_type))
        {
            valueText.text = FormatValue(value);
            costText.text = "MAX";

            upgradeButton.interactable = false;

            return;
        }

        // 다음 능력치
        double nextValue = _upgradeData.GetNextValue(_type);
        valueText.text = $"{FormatValue(value)} → {FormatValue(nextValue)}";
        // 비용
        double cost = _upgradeData.GetCost(_type);
        costText.text = cost.ToString("N0") + " Shard";

        // 버튼 상호작용
        upgradeButton.interactable =
            double.IsFinite(cost) &&
            cost > 0 &&
            _currency.Shard >= cost;
    }

    private string FormatValue(double value)
    {
        return _type switch
        {
            CannonUpgradeType.AttackRate => $"{value:0.00}s",

            _ => value.ToString("0.##")
        };
    }

    private void OnDestroy()
    {
        upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
    }
}