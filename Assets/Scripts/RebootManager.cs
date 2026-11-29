using System;
using UnityEngine;

public class RebootManager : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private CurrencyManager currency;

    [SerializeField] private CannonManager cannonManager;
    [SerializeField] private CannonUpgradeManager upgradeManager;

    [SerializeField] private CannonShopUI cannonShopUI;

    [Header("환생 설정")]
    [SerializeField, Min(1)] private int minRebootStage = 3;
    [SerializeField, Min(1)] private int baseCoreReward = 2;
    [SerializeField, Min(1)] private int stagesPerExtraCore = 2;

    public int RebootCount { get; private set; }

    public bool IsRebooting { get; private set; }

    public event Action OnRebooted;


    // 코어 보상 획득
    public int GetCoreReward()
    {
        int stage = stageManager.Stage;

        if (stage < minRebootStage)
            return 0;

        return baseCoreReward + (stage - minRebootStage) / stagesPerExtraCore;
    }


    // 환생 가능 여부
    public bool CanReboot()
    {
        return !IsRebooting && GetCoreReward() > 0;
    }

    // 환생 시도

    public bool TryReboot()
    {
        if (CanReboot() == false)
            return false;

        int reward = GetCoreReward();

        IsRebooting = true;

        try
        {
            // 진행중인 전투 중단
            stageManager.StopRun();

            // 이전 강화 데이터 참조 제거
            cannonShopUI.ResetUI();

            // 일반 업글 초기화
            cannonManager.ClearCannons();
            upgradeManager.ResetUpgrades();
            currency.ResetShard();

            // 영구 재화, 환생 횟수
            RebootCount++;
            currency.AddCore(reward);

            // 새로운 게임 시작
            cannonManager.SpawnBasicCannon();
            stageManager.StartNewRun();

            SoundManager.Instance.PlayReboot();
        }
        finally
        {
            IsRebooting = false;
        }

        OnRebooted?.Invoke();

        return true;
    }


    // 환생
    public void Reboot()
    {
        TryReboot();
    }
}