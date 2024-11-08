using StarterAssets;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject canvas;

    private bool isPaused = false;

    private void Start() {
        //lock player in place
        player.GetComponent<StarterAssetsInputs>().cursorLocked = true;
        player.GetComponent<StarterAssetsInputs>().SetCursorState(true);
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = true;
        player.GetComponent<FirstPersonController>().enabled = true;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            PauseGame();
        }
    }

    private void PauseGame() {
        //lock player in place
        player.GetComponent<StarterAssetsInputs>().cursorLocked = isPaused;
        player.GetComponent<StarterAssetsInputs>().SetCursorState(isPaused);
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = isPaused;
        player.GetComponent<FirstPersonController>().enabled = isPaused;

        //remove momentum
        player.GetComponent<StarterAssetsInputs>().move = Vector2.zero;
        player.GetComponent<StarterAssetsInputs>().look = Vector2.zero;


        switch (isPaused) {
            case true:
                isPaused = false;
                //make all game components unpause
                pauseCanvas.SetActive(false);
                break;
            case false:
                isPaused = true;
                //make all game components pause
                pauseCanvas.SetActive(true);
                pauseMenu.SetActive(true);
                optionsMenu.SetActive(false);
                break;
        }
    }

    public void Resume() {
        canvas.GetComponent<AudioSource>().Play();
        //Runs when resume button is clicked
        PauseGame();
    }

    public void Options() {
        canvas.GetComponent<AudioSource>().Play();
        //Runs when options button is clicked
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void Quit() {
        canvas.GetComponent<AudioSource>().Play();
        //Runs when quit button is clicked
        Application.Quit();
    }

    public void Return() {
        canvas.GetComponent<AudioSource>().Play();
        //Runs when return button is clicked
        pauseMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }
}
