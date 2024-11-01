using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObtainGun : MonoBehaviour
{
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject gun;
    [SerializeField] private GameObject playerGun;
    private bool inTrigger = false;
    private Camera cam;

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && inTrigger && hit.transform.CompareTag("Gun")) {
            //display "press e to equip"
            indicator.SetActive(true);

            //highlight gun
            gun.GetComponent<Outline>().enabled = true;

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                //equip gun
                playerGun.SetActive(true);
                gun.SetActive(false);
            }
        } else {
            //hide text
            indicator.SetActive(false);

            //remove gun outline
            gun.GetComponent<Outline>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other) {
        inTrigger = true;
    }

    private void OnTriggerExit(Collider other) {
        inTrigger = false;
    }
}
