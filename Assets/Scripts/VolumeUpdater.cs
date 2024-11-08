using UnityEngine;

public class VolumeUpdater : MonoBehaviour
{
    private float volume;

    private void Start() {
        volume = GetComponent<AudioSource>().volume;
    }

    private void Update() {
        GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("Volume", 0.5f) * volume;
    }
}
