using UnityEngine;

public class PickUpChip : MonoBehaviour
{
    [SerializeField] private GameObject npc;

    private void OnEnable() {
        //make npc exit card giving animation when player takes keycard
        npc.GetComponent<Animator>().SetTrigger("GiveCard");
    }
}
