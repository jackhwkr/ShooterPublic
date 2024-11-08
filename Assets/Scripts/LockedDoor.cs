using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [SerializeField] GameObject indicator;
    [SerializeField] GameObject door1;
    [SerializeField] GameObject door2;
    [SerializeField] GameObject keycard;
    [SerializeField] AudioClip accessBeep;

    private bool inTrigger = false;
    private Camera cam;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 2f) && inTrigger && hit.transform.CompareTag("CardReader")) {
            //display "press e to interact"
            indicator.SetActive(true);

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                if (keycard.activeSelf) {
                    //play positive sound effect
                    hit.transform.gameObject.GetComponent<AudioSource>().PlayOneShot(accessBeep);

                    //open door
                    door1.GetComponent<Animator>().SetTrigger("UpdateState");
                    door2.GetComponent<Animator>().SetTrigger("UpdateState");
                } else {
                    //play negative sound effect
                    hit.transform.gameObject.GetComponent<AudioSource>().Play();
                }
            }
        } else if (inTrigger) {
            //hide text
            indicator.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other) {
        inTrigger = true;
    }

    private void OnTriggerExit(Collider other) {
        inTrigger = false;
        indicator.SetActive(false);
    }
}
