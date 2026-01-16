using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class OptionSceneManager : MonoBehaviour
{
    [SerializeField] private Slider VolumeSlider;
    [SerializeField] private TMP_Dropdown DifficultyDropDown;

    
    // Start is called before the first frame update
    void Start()
    {
        AudioListener.volume = 1f;
        float Mvolume = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        VolumeSlider.value = Mvolume;
        OnVolumeChanged(Mvolume);
        

        VolumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        int savedDiff = PlayerPrefs.GetInt("Difficulty", 0);
        DifficultyDropDown.value = savedDiff;
        DifficultyDropDown.onValueChanged.AddListener(OnDifficultyChanged);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string SelectTitleScene = "Title";



    public void SelectBackButton()
    {
        SceneManager.LoadScene(SelectTitleScene);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void OnDifficultyChanged(int value)
    {
        PlayerPrefs.SetInt("Difficulty", value);
        PlayerPrefs.Save();

        
       
    }
}


