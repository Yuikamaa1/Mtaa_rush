using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioVolumeLoader : MonoBehaviour
{
    public enum VolumeType { Music, SFX }
    public VolumeType volumeType;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateVolume();
    }

    private void OnEnable()
    {
        SettingsMenuController.OnVolumesChanged += UpdateVolume;
        UpdateVolume();
    }

    private void OnDisable()
    {
        SettingsMenuController.OnVolumesChanged -= UpdateVolume;
    }

    public void UpdateVolume()
    {
        if (audioSource == null) return;

        audioSource.volume = volumeType == VolumeType.Music
            ? PlayerPrefs.GetFloat(SettingsMenuController.MusicKey, 1f)
            : PlayerPrefs.GetFloat(SettingsMenuController.SfxKey, 1f);
    }
}