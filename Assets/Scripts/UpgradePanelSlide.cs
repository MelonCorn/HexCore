using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class UpgradePanelSlide : MonoBehaviour
{
    [SerializeField] private float duration = 0.25f;

    private RectTransform _rect;
    private CanvasGroup _canvasGroup;

    private float _progress;
    private float _targetProgress;

    public bool IsOpen => _targetProgress == 1f;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();

        _progress = 0f;
        _targetProgress = 0f;

        _canvasGroup.blocksRaycasts = false;

        ApplyPosition();
    }

    private void Update()
    {
        if (_progress == _targetProgress)
            return;

        _progress = Mathf.MoveTowards(_progress, _targetProgress, Time.unscaledDeltaTime / Mathf.Max(duration, 0.001f));

        ApplyPosition();
    }

    private void ApplyPosition()
    {
        float t = Mathf.SmoothStep(0f, 1f, _progress);

        Vector2 position = _rect.anchoredPosition;

        position.y = Mathf.Lerp(-_rect.rect.height, 0f, t);

        _rect.anchoredPosition = position;
    }

    public void Open()
    {
        _targetProgress = 1f;
        _canvasGroup.blocksRaycasts = true;
    }

    public void Close()
    {
        _targetProgress = 0f;
        _canvasGroup.blocksRaycasts = false;
    }
}