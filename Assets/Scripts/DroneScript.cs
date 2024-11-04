using UnityEngine;

public class DroneScript : MonoBehaviour
{
    [SerializeField] public int moveMode = 0;
    // 0 = stationary
    // 1 = moves left to right, 3.27, 0
    // 2 = ?, 2.4, 1 

    private float timeModifier;
    private float speed = 2f;
    [SerializeField] private float time = 0f;

    [SerializeField] private Vector3 targetPos = Vector3.zero;

    private bool moving = false;

    private bool posDirY = true;
    private bool posDirZ = true;

    private void Start() {
        timeModifier = Random.Range(0f, 5f);
        switch (moveMode) {
            case 0:
                break;
            case 1:
                transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, (Mathf.Sin((Time.time + timeModifier) * speed) + 1f) * 1.635f);
                break;
            case 2:
                speed = Random.Range(1, 5);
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
        float moveFactor = ((0.05f * time) < 1f) ? ((0.05f * time)) : 1f;


        /*if (posDirY) {
            reroll = (targetPos.y - transform.localPosition.y <= 0.01f) ? true : reroll;
        }

        if (posDirZ) {
            reroll = (targetPos.z - transform.localPosition.z <= 0.01f) ? true : reroll;
        }*/

        if (Vector3.Distance(transform.localPosition, targetPos) < 0.1f) {
            reroll = true;
        }

        if (reroll) {
            NewPath();
        } else {
            Debug.Log("Moved drone from (" + transform.localPosition.x + ", " + transform.localPosition.y + ", " + transform.localPosition.z + ") to (" + Vector3.Lerp(transform.localPosition, targetPos, moveFactor).x + ", " + Vector3.Lerp(transform.localPosition, targetPos, moveFactor).y + ", " + Vector3.Lerp(transform.localPosition, targetPos, moveFactor).z + "), moveFactor = " + moveFactor + ".");
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, moveFactor);
        }
    }

    private void NewPath() {
        targetPos = new Vector3(transform.localPosition.x, Random.Range(1, 2.4f), Random.Range(0, 3.27f));
        posDirY = (targetPos.y > transform.localPosition.y);
        posDirZ = (targetPos.z > transform.localPosition.z);
        time = 0f;
    }

    public void StartMoving() {
        moving = true;
    }
}
