using UnityEngine;

public class EquipItem : MonoBehaviour
{
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject item;
    [SerializeField] private GameObject playerItem;
    private bool inTrigger = false;
    private Camera cam;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && inTrigger && hit.transform.CompareTag("Equippable")) {
            //display "press e to equip"
            indicator.SetActive(true);

            //highlight item
            item.GetComponent<Outline>().enabled = true;

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                //equip item
                playerItem.SetActive(true);
                item.SetActive(false);
            }
        } else if (inTrigger) {
            //hide text
            indicator.SetActive(false);

            //remove item outline
            item.GetComponent<Outline>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other) {
        inTrigger = true;
    }

    private void OnTriggerExit(Collider other) {
        inTrigger = false;

        //hide text
        indicator.SetActive(false);

        //remove item outline
        item.GetComponent<Outline>().enabled = false;
    }
}
