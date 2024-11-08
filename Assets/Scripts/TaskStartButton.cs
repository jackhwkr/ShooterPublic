using UnityEngine;
using UnityEngine.UI;

public class TaskStartButton : MonoBehaviour
{
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject border;
    [SerializeField] private GameObject targets;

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
                //hide outline
                border.GetComponent<Image>().enabled = false;

                targets.GetComponent<TaskScript>().StartTask();
                transform.parent.GetChild(3).GetChild(5).GetChild(0).gameObject.SetActive(false);
                transform.parent.GetChild(3).GetChild(5).GetChild(1).gameObject.SetActive(false);
            }

        } else if (inTrigger) {
            //hide text
            indicator.SetActive(false);

            //hide outline
            border.GetComponent<Image>().enabled = false;
        }
    }

    private void OnDisable() {
        if (indicator != null) {
            indicator.SetActive(false);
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
