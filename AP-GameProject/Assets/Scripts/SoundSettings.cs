using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider volumeSlider;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 1f);

        if (volumeSlider != null)
        {
            volumeSlider.value = volume;
        }

        SetVolume(volume);
    }

    public void SetVolume(float value)
    {
        if (mixer != null)
        {
            float db = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;
            mixer.SetFloat("MasterVolume", db);
        }

        PlayerPrefs.SetFloat("Volume", value);
    }
}
