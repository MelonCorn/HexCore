using TMPro;
using UnityEngine;

public class RebootUI : MonoBehaviour
{
    [SerializeField] private RebootManager rebootManager;

    [SerializeField] private GameObject confirmPopup;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI noticeText;

    private void Awake()
    {
        confirmPopup.SetActive(false);
        HideNotice();
    }

    // 환생 팝업 열기
    public void OpenPopup()
    {
        if (rebootManager.CanReboot() == false)
        {
            noticeText.gameObject.SetActive(true);

            CancelInvoke(nameof(HideNotice));
            Invoke(nameof(HideNotice), 2f);

            return;
        }

        HideNotice();

        int reward = rebootManager.GetCoreReward();

        rewardText.text = $"+{reward} Core";

        confirmPopup.SetActive(true);
    }

    private void HideNotice()
    {
        noticeText.gameObject.SetActive(false);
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