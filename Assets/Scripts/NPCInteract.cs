using StarterAssets;
using UnityEngine;
using TMPro;

public class NPCInteract : MonoBehaviour
{
    [SerializeField] private GameObject chatBox;
    [SerializeField] private GameObject indicator;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject npc;
    [SerializeField] private GameObject keycard;

    private RaycastHit hit;
    private Camera cam;
    public int NPC_dialogueState = 0;
    private int NPC_dialogueSubstate = 0;
    private bool inTrigger = false;
    private bool inConversation = false;

    private static readonly string[] greeting = new string[10] {
        "Greetings Cadet!",
        "Welcome to the aim training program.",
        "Here you'll be assessed on your performance to determine your suitability for combat.",
        "The door on your right leads to the training room.",
        "Once you're in the room, your training blaster will be in the cabinet to the left.",
        "It will be able to shoot the hologram drones in the training tasks, and will lock itself from shooting anything else to prevent accidents.",
        "Hardly a surprise how many incidents arose when they used to give you rookies real guns....",
        "Use this to complete the three training tasks, then return to me.",
        "Keep in mind your performance is being observed by your superiors, so try not to disappoint them.",
        "Insufficient performance typically results in termination after all."
    };

    private static readonly string[] idle = new string[2] { 
        "You have not completed the training tasks.", 
        "Get to work." 
    };

    private static readonly string[] reward = new string[5] {
        "Congratulations! You have completed your basic combat training.",
        "If the observers deem your performance sufficient, you will be called back for further training soon.",
        "Take this keycard to unlock the door to your left.",
        "That will lead you to the exit.",
        "The colony thanks you."
    };

    private static readonly string[] postCredits = new string[2] {
        "Go away.",
        "We have other subjects to assess, so hurry up and leave."
    };

    private string[][] dialogue = new string[][] {
        greeting, 
        idle, 
        reward, 
        postCredits
    };

    private void Start() {
        cam = Camera.main;
    }

    private void Update() {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 100f) && inTrigger && hit.transform.CompareTag("NPC") && !inConversation) {
            indicator.SetActive(true);

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                GetComponent<AudioSource>().Play();
                ToggleConvo(true);
            }

        } else if (inConversation) {
            //display text
            chatBox.transform.GetChild(0).GetComponent<TMP_Text>().text = dialogue[NPC_dialogueState][NPC_dialogueSubstate];

            //detect for e presses
            if (Input.GetKeyDown(KeyCode.E)) {
                GetComponent<AudioSource>().Play();
                if (NPC_dialogueSubstate + 1 == dialogue[NPC_dialogueState].Length) {
                    ToggleConvo(false);
                    if (NPC_dialogueState == 2) {
                        //make keycard obtainable
                        keycard.transform.tag = "Equippable";

                        //play giving animation
                        npc.GetComponent<Animator>().SetTrigger("GiveCard");
                    }
                    NPC_dialogueSubstate = 0;
                    
                    //progresses to next dialogue state if in state 0 or 2, else loops current state
                    NPC_dialogueState = NPC_dialogueState switch {
                        0 => 1,
                        2 => 3,
                        _ => NPC_dialogueState
                    };
                } else {
                    NPC_dialogueSubstate++;
                }
            }
        } else if (inTrigger) {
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

    private void ToggleConvo(bool on) {
        //lock player in place
        player.GetComponent<StarterAssetsInputs>().cursorLocked = !on;
        player.GetComponent<StarterAssetsInputs>().cursorInputForLook = !on;
        player.GetComponent<FirstPersonController>().enabled = !on;

        //remove momentum
        player.GetComponent<StarterAssetsInputs>().move = Vector2.zero;
        player.GetComponent<StarterAssetsInputs>().look = Vector2.zero;

        //hide indicator
        indicator.SetActive(!on);

        //display chatBox
        chatBox.SetActive(on);

        inConversation = on;
    }
}
