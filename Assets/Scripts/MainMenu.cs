using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject brightnessCanvas;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject optionsMenu;

    private GameObject canvas;

    void Start()
    {
        canvas = gameObject;

        //load player preferences

        PlayerPrefs.SetFloat("Volume", PlayerPrefs.GetFloat("Volume", 0.5f));

        PlayerPrefs.SetFloat("Brightness", PlayerPrefs.GetFloat("Brightness", 0f));
        brightnessCanvas.GetComponent<Image>().color = new Color(0, 0, 0, PlayerPrefs.GetFloat("Brightness"));

        PlayerPrefs.SetInt("Fullscreen", PlayerPrefs.GetInt("Fullscreen", 1));
        Screen.fullScreen = PlayerPrefs.GetInt("Fullscreen") == 0;

        PlayerPrefs.Save();
    }

    public void StartGame() {
        transform.GetComponent<AudioSource>().Play();
        SceneManager.LoadScene(1);
    }

    public void Options() {
        canvas.GetComponent<AudioSource>().Play();
        //runs when options button is clicked
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void Quit() {
        canvas.GetComponent<AudioSource>().Play();
        //runs when quit button is clicked
        Application.Quit();
    }

    public void Return() {
        canvas.GetComponent<AudioSource>().Play();
        //runs when return button is clicked
        mainMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }
}
