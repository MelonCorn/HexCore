using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoreUpgradeItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private TextMeshProUGUI costText;

    [SerializeField] private Button upgradeButton;

    private CannonDataSO _cannonData;
    private CoreUpgradeDef _definition;
    private CoreUpgradeManager _manager;
    private CurrencyManager _currency;

    public void Initialize(CannonDataSO cannonData, CoreUpgradeDef def, CoreUpgradeManager manager, CurrencyManager currency)
    {
        _cannonData = cannonData;
        _definition = def;
        _manager = manager;
        _currency = currency;

        nameText.text = def.type.ToString();

        upgradeButton.onClick.AddListener(OnClicked);

        Refresh();
    }

    private void OnClicked()
    {
        _manager.TryUpgrade(_cannonData, _definition.type);
    }

    public void Refresh()
    {
        int level = _manager.GetLevel(_cannonData, _definition.type);

        int maxLevel = _definition.maxLevel;

        bool isMax = level >= maxLevel;

        levelText.text = $"Lv. {level} / {maxLevel}";

        valueText.text = isMax ? level.ToString() : $"{level} → {level + 1}";

        costText.text = isMax ? "MAX" : "1 Core";

        upgradeButton.interactable = !isMax && _currency.Core >= CoreUpgradeManager.UpgradeCost;
    }

    private void OnDestroy()
    {
        upgradeButton.onClick.RemoveListener(OnClicked);
    }
}