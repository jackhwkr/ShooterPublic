using UnityEngine;
using TMPro;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] GameObject indicator;
    [SerializeField] GameObject door;
    private bool inTrigger = false;
    private Camera cam;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && inTrigger && hit.transform.CompareTag("Door")) {
            //display "press e to use door"
            indicator.SetActive(true);

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                //open door
                door.GetComponent<Animator>().SetTrigger("UpdateState");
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
