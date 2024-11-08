using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    private void Start() {
        //disable meshrenderer components to hide object
        transform.parent.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
        transform.parent.GetChild(1).GetComponent<MeshRenderer>().enabled = false;

        //set layer to 2, making it hidden from raycast rays
        transform.parent.parent.GetChild(0).GetChild(0).gameObject.layer = 2;
        transform.parent.parent.GetChild(0).GetChild(1).gameObject.layer = 2;

        //destroy object once explosion has finished
        Destroy(transform.parent.parent.gameObject, 1f);
    }
}
