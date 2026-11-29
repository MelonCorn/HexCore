using TMPro;
using UnityEngine;

public class RebootUI : MonoBehaviour
{
    [SerializeField] private RebootManager rebootManager;

    [SerializeField] private GameObject confirmPopup;
    [SerializeField] private TextMeshProUGUI rewardText;

    private void Awake()
    {
        confirmPopup.SetActive(false);
    }

    // 환생 팝업 열기
    public void OpenPopup()
    {
        if (!rebootManager.CanReboot())
            return;

        int reward = rebootManager.GetCoreReward();

        rewardText.text = $"+{reward} Core";

        confirmPopup.SetActive(true);
    }

    // 환생 취소
    public void ClosePopup()
    {
        confirmPopup.SetActive(false);
    }

    // 환생 확정
    public void ConfirmReboot()
    {
        if (rebootManager.TryReboot())
            ClosePopup();
    }
}