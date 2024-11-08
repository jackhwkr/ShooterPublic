using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScript : MonoBehaviour
{
    [SerializeField] private GameObject fadeOverlay;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private GameObject player;
    private float timer = 0f;
    private bool inTrigger = false;

    private void Update() {
        if (inTrigger) {
            FadeOut();
        }
    }

    private void FadeOut() {
        //fade out in increments so that it will take 1.5 seconds in total
        timer = (timer + Time.deltaTime <= 1.5f) ? timer + Time.deltaTime : 1.5f;
        fadeOverlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, timer / 1.5f);

        if (timer == 1.5f) {
            StartCoroutine(GameOver());
        }
    }

    private IEnumerator GameOver() {
        //lock player in place
        player.GetComponent<StarterAssetsInputs>().cursorLocked = false;
        player.GetComponent<StarterAssetsInputs>().SetCursorState(false);
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = false;
        player.GetComponent<FirstPersonController>().enabled = false;

        //display game over text for two seconds
        gameOverText.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        gameOverText.SetActive(false);

        inTrigger = false;

        //send back to main menu
        SceneManager.LoadScene(0);
    }

    private void OnTriggerEnter(Collider other) {
        inTrigger = true;
    }
}
