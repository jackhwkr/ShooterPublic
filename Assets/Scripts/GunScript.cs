using UnityEngine;
using TMPro;
using StarterAssets;

public class GunScript : MonoBehaviour
{
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip errorSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private GameObject player;

    private Camera cam;
    private bool canShoot = false;
    private RaycastHit hit;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        CheckTarget();

        if (Input.GetKeyDown(KeyCode.Mouse0)) {
            Shoot();
        }
    }

    private void OnEnable() {
        //play equip sound
        GetComponent<AudioSource>().Play();
    }

    private void CheckTarget() {
        //update gun target indicator 
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && hit.transform.CompareTag("Drone")) {
            transform.GetChild(2).GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = ":)";
            transform.GetChild(2).GetChild(0).GetChild(2).GetComponent<TMP_Text>().color = Color.green;
        } else {
            transform.GetChild(2).GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = ":(";
            transform.GetChild(2).GetChild(0).GetChild(2).GetComponent<TMP_Text>().color = Color.red;
        }
        //check if gun can shoot
        canShoot = Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && hit.transform.CompareTag("Drone");
    }

    private void Shoot() {
        if (player.GetComponent<StarterAssetsInputs>().cursorLocked) {
            switch (canShoot) {
                case true:
                    //play shoot sound
                    GetComponent<AudioSource>().PlayOneShot(shootSound);
                    hit.transform.parent.GetChild(2).transform.gameObject.SetActive(true);
                    break;
                case false:
                    //play error sound
                    GetComponent<AudioSource>().PlayOneShot(errorSound);
                    break;
            }
        }
    }
}
