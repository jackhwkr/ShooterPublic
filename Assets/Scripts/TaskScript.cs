using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaskScript : MonoBehaviour
{
    private int currentTask = 0;

    private float[] time = new float[3] { 5f, 5f, 10f };
    private int[] spawns = new int[3] { 5, 4, 10 };
    [SerializeField] private GameObject[] taskScreens = new GameObject[3];

    private bool taskActive = false;
    private float timer = 0f;

    [SerializeField] private GameObject drone;
    [SerializeField] private GameObject beginTask;
    [SerializeField] private GameObject NPC;

    private void Update() {
        if (taskActive) {
            bool taskWon = false;
            int count = 0;

            //counts the number of drones with disabled meshrenderers attached to the current level
            for (int i = 0; i < transform.GetChild(currentTask).childCount; i++) {
                if (transform.GetChild(currentTask).GetChild(i).GetChild(0).GetChild(0).GetComponent<MeshRenderer>().enabled == false) {
                    count++;
                }

                //if zero drones have enabled meshrenderers, win task
                taskWon = (count == transform.GetChild(currentTask).childCount);
            }

            //adds time of previous frame to float to measure time
            timer += Time.deltaTime;

            //if timer exceeds time limit and task hasnt been completed
            if (timer >= time[currentTask] && !taskWon) {
                for (int i = 0; i < transform.GetChild(currentTask).childCount; i++) {
                    //enable explosion on each drone, destroying the object
                    transform.GetChild(currentTask).GetChild(i).GetChild(0).GetChild(2).gameObject.SetActive(true);
                }

                //disable timer progress bar
                beginTask.transform.GetChild(2).gameObject.SetActive(false);

                taskActive = false;

                //enable start button and hover overlay
                beginTask.transform.GetChild(0).gameObject.SetActive(true);
                beginTask.transform.GetChild(1).gameObject.SetActive(true);

                //enable task trigger
                beginTask.transform.parent.parent.GetChild(4).gameObject.SetActive(true);
            }

            //fill progress bar with percentage of time limit reached
            beginTask.transform.GetChild(2).GetChild(0).GetComponent<Image>().fillAmount = timer / (float)time[currentTask];

            if (taskWon) {
                //disable timer progress bar
                beginTask.transform.GetChild(2).gameObject.SetActive(false);

                taskActive = false;

                //run win coroutine
                StartCoroutine(TaskComplete());
            }
        }
    }

    public void StartTask() {
        timer = 0f;
        beginTask.transform.GetChild(2).transform.gameObject.SetActive(true);
        for (int i = 0; i < spawns[currentTask]; i++) {
            //create new gameobject with drone prefab
            GameObject go = Instantiate(drone, transform.GetChild(currentTask));

            //set drone to random position within specified ranges
            go.transform.localPosition = new Vector3(5.405f, Random.Range(1, 2.4f), Random.Range(0, 3.27f));

            go.GetComponent<DroneScript>().moveMode = currentTask;
            go.transform.name = "Drone " + (i + 1);
        }
        taskActive = true;

        //disable task trigger
        beginTask.transform.parent.parent.GetChild(4).gameObject.SetActive(false);
    }

    private IEnumerator TaskComplete() {
        //disable task display screen
        taskScreens[currentTask].SetActive(false);

        //enable task complete screen
        beginTask.transform.parent.GetChild(3).gameObject.SetActive(true);

        //increment task number
        currentTask++;

        //update second screen with correct task number
        transform.parent.GetChild(1).GetChild(0).GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = "Tasks Complete:\n\n" + currentTask + "/3";

        yield return new WaitForSecondsRealtime(3f);

        if (currentTask < 3) {
            //disable task complete screen
            beginTask.transform.parent.GetChild(3).gameObject.SetActive(false);

            //enable task display screen
            taskScreens[currentTask].SetActive(true);

            //enable start button and hover overlay
            beginTask.transform.GetChild(0).gameObject.SetActive(true);
            beginTask.transform.GetChild(1).gameObject.SetActive(true);

            //enable task trigger
            beginTask.transform.parent.parent.GetChild(4).gameObject.SetActive(true);
        } else {
            //change task complete screen text to show all tasks complete
            beginTask.transform.parent.GetChild(3).gameObject.GetComponent<TMP_Text>().text = "All Tasks Complete!\nPlease report to receptionist.";

            //inform npc that all tasks are complete
            NPC.GetComponent<NPCInteract>().NPC_dialogueState = 2;
        }
    }
}
