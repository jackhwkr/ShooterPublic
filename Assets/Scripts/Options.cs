using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Options : MonoBehaviour
{
    private float volume = 0.5f;
    private float brightness = 1.0f;
    private bool fullscreen = true;

    [SerializeField] private GameObject brightnessCanvas;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_Dropdown fullscreenDropdown;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject optionsMenu;

    private void Update() {
        brightnessCanvas.GetComponent<Image>().color = new Color(0, 0, 0, brightness);
    }

    private void OnEnable() {
        volumeSlider.value = volume;
        brightnessSlider.value = 1f - brightness;
        //fullscreenDropdown.value = 0;
    }

    private void OnDisable() {
        GetPrefs();
    }

    public void SetPrefs() {
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.SetFloat("Brightness", brightness);
        PlayerPrefs.SetInt("Fullscreen", 1);
    }

    private void GetPrefs() {
        volume = PlayerPrefs.GetFloat("Volume", 0.5f);
        AudioListener.volume = volume;

        brightness = PlayerPrefs.GetFloat("Brightness", 1f);
        brightnessCanvas.GetComponent<Image>().color = new Color(0, 0, 0, brightness);

        fullscreen = (PlayerPrefs.GetInt("Fullscreen", 1) == 1);
        Screen.fullScreen = fullscreen;
    }

    public void SliderUpdate() {
        //Set the value to the sliders values
        volume = volumeSlider.value;
        brightness = 1f - brightnessSlider.value;
    }

    public void Fullscreen() {
        fullscreen = (fullscreenDropdown.itemText.ToString() == "Fullscreen");
        Screen.fullScreen = fullscreen;
        Debug.Log("Fullscreen: " + fullscreen + ", " + fullscreenDropdown.value);
    }

    public void Return() {
        pauseMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }
}
