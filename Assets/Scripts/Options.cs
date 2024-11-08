using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Options : MonoBehaviour
{
    private float volume;
    private float brightness = 0.5f;
    private int fullscreen;

    [SerializeField] private GameObject brightnessCanvas;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_Dropdown fullscreenDropdown;
    [SerializeField] private Slider fillValue;

    private void Start() {
        //sets initial values for setting values
        brightness = PlayerPrefs.GetFloat("Brightness", 0f);
        brightnessSlider.value = brightness;

        volume = PlayerPrefs.GetFloat("Volume", 0f);
        volumeSlider.value = volume;

        fullscreen = PlayerPrefs.GetInt("Fullscreen", 0);
        fullscreenDropdown.value = fullscreen;
    }

    private void Update() {
        //set brightness overlay to desired brightness
        brightnessCanvas.GetComponent<Image>().color = new Color(0, 0, 0, brightness);

        //display correct fill value on slider, as slider is backwards
        fillValue.value = 1 - (brightness / 0.9f);
    }

    private void OnEnable() {
        //displays correct values on sliders and dropdown
        volumeSlider.value = volume;
        brightnessSlider.value = brightness;
        fullscreenDropdown.value = fullscreen;
    }

    private void OnDisable() {
        GetPrefs();
    }

    public void SetPrefs() {
        //play button sound effect
        transform.parent.GetComponent<AudioSource>().Play();

        //save settings
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.SetFloat("Brightness", brightness);
        PlayerPrefs.SetInt("Fullscreen", fullscreen);
        PlayerPrefs.Save();
    }

    private void GetPrefs() {
        volume = PlayerPrefs.GetFloat("Volume", 0.5f);

        brightness = PlayerPrefs.GetFloat("Brightness", 0f);
        if (brightnessCanvas.activeSelf) {
            brightnessCanvas.GetComponent<Image>().color = new Color(0, 0, 0, brightness);
        }

        fullscreen = PlayerPrefs.GetInt("Fullscreen", 0);
        Screen.fullScreen = (fullscreen == 0);
    }

    public void SliderUpdate() {
        //sets the values to the sliders values
        volume = volumeSlider.value;
        brightness = brightnessSlider.value;
    }

    public void Fullscreen() {
        //runs when fullscreen dropdown value is changed
        fullscreen = fullscreenDropdown.value;
        Screen.fullScreen = (fullscreen == 0);
    }
}
