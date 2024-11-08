using UnityEngine;

public class DroneScript : MonoBehaviour
{
    [SerializeField] public int moveMode = 0;
    // 0 = stationary
    // 1 = moves left to right
    // 2 = random movement 

    [SerializeField] private float time = 0f;
    [SerializeField] private Vector3 targetPos = Vector3.zero;

    private float timeModifier;
    private float speed = 2f;
    private bool moving = false;

    private void Start() {
        timeModifier = Random.Range(0f, 5f);
        switch (moveMode) {
            case 0:
                break;
            case 1:
                transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, (Mathf.Sin((Time.time + timeModifier) * speed) + 1f) * 1.635f);
                break;
            case 2:
                NewPath();
                break;
        }
    }

    private void Update() {
        if (moving) {
            switch (moveMode) {
                case 0:
                    break;
                case 1:
                    transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, (Mathf.Sin((Time.time + timeModifier) * speed) + 1f) * 1.635f);
                    break;
                case 2:
                    PathCheck();
                    break;
            }
        } else {
            timeModifier -= Time.deltaTime;
        }
    }

    private void PathCheck() {
        bool reroll = false;
        time += Time.deltaTime;
        float moveFactor = ((0.1f * time) < 1f) ? ((0.1f * time)) : 1f;

        //checks if drone has reached its destination
        if (Vector3.Distance(transform.localPosition, targetPos) < 0.1f) {
            reroll = true;
        }

        if (reroll) {
            NewPath();
        } else {
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, moveFactor);
        }
    }

    private void NewPath() {
        //picks a random location for drone to move towards
        targetPos = new Vector3(transform.localPosition.x, Random.Range(1, 2.4f), Random.Range(0, 3.27f));
        time = 0f;
    }

    public void StartMoving() {
        moving = true;
    }
}
