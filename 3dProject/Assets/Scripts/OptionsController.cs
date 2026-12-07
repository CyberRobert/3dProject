
using UnityEngine;
using UnityEngine.UI;

public class OptionsController : MonoBehaviour
{
    public GameObject optionsPanel;
    public Slider masterVolumeSlider;

    void Start()
    {
        optionsPanel.SetActive(false);

        float savedVolume = PlayerPrefs.GetFloat(
            "MasterVolume", 1f);

        AudioListener.volume = savedVolume;

        masterVolumeSlider.SetValueWithoutNotify(savedVolume);

        masterVolumeSlider.onValueChanged.AddListener(
            SetMasterVolume);
    }

    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }
}

