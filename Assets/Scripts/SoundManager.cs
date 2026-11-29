using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class SoundData
{
    public AudioClip[] clips;

    [Range(0f, 1f)]
    public float volume = 0.5f;

    [Range(0f, 1f)]
    public float cooldown = 0.1f;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;

    [Header("타일")]
    [SerializeField] private SoundData tileHit;
    [SerializeField] private SoundData tileDestroy;

    [Header("게임")]
    [SerializeField] private SoundData upgrade;
    [SerializeField] private SoundData purchase;
    [SerializeField] private SoundData stageTransition;
    [SerializeField] private SoundData reboot;

    [Header("UI")]
    [SerializeField] private SoundData uiClick;

    // 효과음 쿨타임용
    private readonly Dictionary<SoundData, float> _lastPlayTimes = new();

    private void Awake()
    {
        Instance = this;
    }

    public void PlaySFX(SoundData sound)
    {
        if (sound == null || sound.clips == null || sound.clips.Length == 0)
            return;

        float now = Time.unscaledTime;

        if (_lastPlayTimes.TryGetValue(sound, out float lastTime)
            && now - lastTime < sound.cooldown)
        {
            return;
        }

        AudioClip clip = sound.clips[UnityEngine.Random.Range(0, sound.clips.Length)];

        if (clip == null)
            return;

        _lastPlayTimes[sound] = now;

        sfxSource.PlayOneShot(clip, sound.volume);
    }

    public void PlayTileHit() => PlaySFX(tileHit);
    public void PlayTileDestroy() => PlaySFX(tileDestroy);

    public void PlayUpgrade() => PlaySFX(upgrade);
    public void PlayPurchase() => PlaySFX(purchase);
    public void PlayStageClear() => PlaySFX(stageTransition);
    public void PlayReboot() => PlaySFX(reboot);

    public void PlayUIClick() => PlaySFX(uiClick);


    // 마스터 볼륨 설정
    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
    }
}