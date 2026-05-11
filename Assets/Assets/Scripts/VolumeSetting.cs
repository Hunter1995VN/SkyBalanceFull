using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class VolumeSetting : MonoBehaviour
{
    [Header("Slider")]
    [SerializeField] Slider volumeSlider;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }
        else
        {
            Load();
        }
    }
     public void changeVolume()
    {
        AudioListener.volume = volumeSlider.value;
        Save();
    }
    private void Load()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
        AudioListener.volume = volumeSlider.value;
    }
     private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
    }
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    // đóng settings
    public void CloseSettings()
    {
        settingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    
}
