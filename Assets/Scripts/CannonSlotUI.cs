using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CannonSlotUI : MonoBehaviour
{
    private CannonManager cannonManager;
    private CannonShopUI shopUI;
    private CurrencyManager currency;
    
    private CannonDataSO cannonData;

    public CannonDataSO Data => cannonData;

    private bool _isInitialized;

    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Image cannonIcon;
    [SerializeField] private Outline outline;

    public void Initialize(CannonDataSO data, CannonManager manager, CannonShopUI shopUI, CurrencyManager currency)
    {
        cannonData = data;
        cannonManager = manager;
        this.shopUI = shopUI;
        this.currency = currency;

        cannonIcon.sprite = data.icon;
        cannonIcon.color = data.cannonColor;

        _isInitialized = true;

        SetSelected(false);

        if (isActiveAndEnabled == true)
            Subscribe();

        Refresh();
    }

    private void OnEnable()
    {
        if (_isInitialized == false)
            return;

        Subscribe();
        Refresh();
    }

    private void OnDisable()
    {
        if (_isInitialized == false)
            return;

        Unsubscribe();
    }

    private void Subscribe()
    {
        button.onClick.AddListener(OnClicked);

        cannonManager.OnCannonPurchased += Purchased;
        currency.OnShardChanged += ShardChanged;
    }

    private void Unsubscribe()
    {
        button.onClick.RemoveListener(OnClicked);

        cannonManager.OnCannonPurchased -= Purchased;
        currency.OnShardChanged -= ShardChanged;
    }

    private void OnClicked()
    {
        if (cannonManager.IsOwned(cannonData) || cannonManager.TryPurchase(cannonData))
            shopUI.SelectCannon(cannonData);
    }

    private void Purchased(CannonDataSO data)
    {
        Refresh();
    }

    private void ShardChanged(double shard)
    {
        Refresh();
    }

    private void Refresh()
    {
        bool isOwned = cannonManager.IsOwned(cannonData);

        buttonText.text = cannonData.cannonName;

        priceText.gameObject.SetActive(!isOwned);

        if (isOwned == false)
            priceText.text = $"{cannonData.purchaseCost:N0}";

        button.interactable = isOwned || currency.Shard >= cannonData.purchaseCost;
    }

    // 선택 여부
    public void SetSelected(bool isSelected)
    {
        outline.enabled = isSelected;
        outline.effectColor = cannonData.cannonColor;

        Color color = cannonData.cannonColor;

        if (isSelected == false)
        {
            color.r *= 0.65f;
            color.g *= 0.65f;
            color.b *= 0.65f;
        }

        cannonIcon.color = color;
    }
}