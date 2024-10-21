using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject optionsMenu;

    private bool isPaused = false;

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            PauseGame();
        }
    }

    private void PauseGame() {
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
        //Runs when resume button is clicked
        PauseGame();
    }

    public void Options() {
        //Runs when options button is clicked
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    public void Quit() {
        //Runs when quit button is clicked
        Application.Quit();
    }
}
