using UnityEngine;

public class DoorSFX : MonoBehaviour
{
    public void PlaySound() {
        transform.parent.GetComponent<AudioSource>().Play();
    }
}
