using UnityEngine;
using TMPro;

public class StageUI : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private TextMeshProUGUI stageText;

    private void OnEnable()
    {
        stageManager.OnStageChanged += UpdateStage;
        UpdateStage(stageManager.Stage);
    }

    private void OnDisable()
    {
        stageManager.OnStageChanged -= UpdateStage;
    }

    private void UpdateStage(int stage)
    {
        stageText.text = $"STAGE {stage}";
    }
}