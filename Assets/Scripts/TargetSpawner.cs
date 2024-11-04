using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab;

    private void Start() {
        Stage3();
    }

    private void Stage3() {
        for (int i = 0; i < 10; i++) {
            GameObject go = Instantiate(targetPrefab, this.transform.GetChild(2));
            go.transform.localPosition = new Vector3(5.405f, Random.Range(1, 2.4f), Random.Range(0, 3.27f));
            go.GetComponent<DroneScript>().moveMode = 2;
            go.transform.name = "Drone " + (i + 1);
        }
    }
}
