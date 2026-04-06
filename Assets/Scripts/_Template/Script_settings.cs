using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Script_settings : MonoBehaviour
{
    public Slider volume_slider;
    public TMP_Dropdown languange_dropdown;
    public Toggle sound_on, sound_off;
    public TextMeshProUGUI text_persentase_volume;
    public float value_persentase_volume;
    // Start is called before the first frame update
    void Start()
    {
        volume_slider.value = PlayerPrefs.GetFloat("PP_volume_sound" + Application.productName, 0);
        languange_dropdown.value = PlayerPrefs.GetInt("PP_languange" + Application.productName, 0);
        sound_on.isOn = intToBool((PlayerPrefs.GetInt("PP_sound_on")));
        sound_off.isOn = intToBool((PlayerPrefs.GetInt("PP_sound_off")));
        value_persentase_volume = PlayerPrefs.GetFloat("PP_volume_sound" + Application.productName);
        text_persentase_volume.text = (value_persentase_volume * 100f).ToString("F0") + "%";

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SaveValueSettings()
    {

        PlayerPrefs.SetFloat("PP_volume_sound" + Application.productName, volume_slider.value);
        PlayerPrefs.SetInt("PP_languange" + Application.productName, languange_dropdown.value);
        PlayerPrefs.SetInt("PP_sound_on" , BoolToInt(sound_on.isOn));
        PlayerPrefs.SetInt("PP_sound_off" , BoolToInt(sound_off.isOn));
        PlayerPrefs.SetFloat("PP_persentase_volume" + Application.productName, value_persentase_volume);

        
    }
    public void SoundOnOff()
    {
        if (sound_on.isOn)
        {
            volume_slider.value = 1;
        }
        if (sound_off.isOn)
        {
            volume_slider.value = 0;

        }
    }

    public void SliderVolumeSound()
    {
        if (volume_slider.value != 0)
        {
            sound_on.isOn = true;
        }
        else
        {
            sound_off.isOn = true;
        }
    }

    public void ShowPersentaseVolume()
    {
        value_persentase_volume = volume_slider.value * 100;
        text_persentase_volume.text = value_persentase_volume.ToString("F0")+" %";
    }
    int BoolToInt(bool val)
    {
        if (val)
            return 1;
        else
            return 0;
    }

    bool intToBool(int val)
    {
        if (val != 0)
            return true;
        else
            return false;
    }
}
