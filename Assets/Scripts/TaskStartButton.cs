using UnityEngine;
using UnityEngine.UI;

public class TaskStartButton : MonoBehaviour
{
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject border;
    private bool inTrigger = false;
    private Camera cam;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && inTrigger && hit.transform.CompareTag("TaskButton")) {
            //display "press e to interact"
            indicator.SetActive(true);

            //display outline
            border.GetComponent<Image>().enabled = true;

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {

            }
        } else if (inTrigger) {
            //hide text
            indicator.SetActive(false);

            //hide outline
            border.GetComponent<Image>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other) {
        inTrigger = true;
    }

    private void OnTriggerExit(Collider other) {
        inTrigger = false;
        indicator.SetActive(false);
        border.GetComponent<Image>().enabled = false;
    }
}
