using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuController : MonoBehaviour
{
    public const string MusicKey = "MusicVolume";
    public const string SfxKey = "SFXVolume";

    public static event Action OnVolumesChanged;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Icon Buttons & Images")]
    public Button musicIconButton;
    public Image musicIconImage;
    public Button sfxIconButton;
    public Image sfxIconImage;

    [Header("Icon Sprites (Assets/prefabs/icons/settingsIcons)")]
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    [Header("Optional: Direct Scene Sources")]
    public AudioSource[] musicSources; // mainMenuFx, gameEndFX, PauseFX
    public AudioSource[] sfxSources;   // desertRunFx

    private float lastNonZeroMusic = 1f;
    private float lastNonZeroSfx = 1f;

    private void OnEnable()
    {
        float savedMusic = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1f));
        float savedSfx = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));

        if (savedMusic > 0.001f) lastNonZeroMusic = savedMusic;
        if (savedSfx > 0.001f) lastNonZeroSfx = savedSfx;

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(savedMusic);
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(savedSfx);
            sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }

        if (musicIconButton != null)
        {
            musicIconButton.onClick.RemoveListener(ToggleMusicMute);
            musicIconButton.onClick.AddListener(ToggleMusicMute);
        }

        if (sfxIconButton != null)
        {
            sfxIconButton.onClick.RemoveListener(ToggleSfxMute);
            sfxIconButton.onClick.AddListener(ToggleSfxMute);
        }

        ApplyVolumes(savedMusic, savedSfx);
        RefreshIcons(savedMusic, savedSfx);
    }

    private void OnDisable()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);

        if (musicIconButton != null)
            musicIconButton.onClick.RemoveListener(ToggleMusicMute);

        if (sfxIconButton != null)
            sfxIconButton.onClick.RemoveListener(ToggleSfxMute);
    }

    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp01(value);
        if (value > 0.001f) lastNonZeroMusic = value;

        PlayerPrefs.SetFloat(MusicKey, value);
        PlayerPrefs.Save();

        ApplyMusicVolume(value);
        RefreshMusicIcon(value);
        OnVolumesChanged?.Invoke();
    }

    public void SetSfxVolume(float value)
    {
        value = Mathf.Clamp01(value);
        if (value > 0.001f) lastNonZeroSfx = value;

        PlayerPrefs.SetFloat(SfxKey, value);
        PlayerPrefs.Save();

        ApplySfxVolume(value);
        RefreshSfxIcon(value);
        OnVolumesChanged?.Invoke();
    }

    public void ToggleMusicMute()
    {
        float current = PlayerPrefs.GetFloat(MusicKey, 1f);
        float target = current <= 0.001f ? lastNonZeroMusic : 0f;

        if (musicSlider != null)
            musicSlider.value = target; // Triggers SetMusicVolume
        else
            SetMusicVolume(target);
    }

    public void ToggleSfxMute()
    {
        float current = PlayerPrefs.GetFloat(SfxKey, 1f);
        float target = current <= 0.001f ? lastNonZeroSfx : 0f;

        if (sfxSlider != null)
            sfxSlider.value = target; // Triggers SetSfxVolume
        else
            SetSfxVolume(target);
    }

    private void ApplyVolumes(float musicVol, float sfxVol)
    {
        ApplyMusicVolume(musicVol);
        ApplySfxVolume(sfxVol);
    }

    private void ApplyMusicVolume(float musicVol)
    {
        if (musicSources == null) return;
        foreach (AudioSource source in musicSources)
            if (source != null) source.volume = musicVol;
    }

    private void ApplySfxVolume(float sfxVol)
    {
        if (sfxSources == null) return;
        foreach (AudioSource source in sfxSources)
            if (source != null) source.volume = sfxVol;
    }

    private void RefreshIcons(float musicVol, float sfxVol)
    {
        RefreshMusicIcon(musicVol);
        RefreshSfxIcon(sfxVol);
    }

    private void RefreshMusicIcon(float vol)
    {
        if (musicIconImage == null) return;
        musicIconImage.sprite = vol <= 0.001f ? musicOffSprite : musicOnSprite;
    }

    private void RefreshSfxIcon(float vol)
    {
        if (sfxIconImage == null) return;
        sfxIconImage.sprite = vol <= 0.001f ? sfxOffSprite : sfxOnSprite;
    }
}