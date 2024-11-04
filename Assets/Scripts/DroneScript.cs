using UnityEngine;

public class DroneScript : MonoBehaviour
{
    private int moveMode = 1;
    // 0 = stationary
    // 1 = moves left to right, 3.27, 0
    // 2 = ?

    private float speed = 3.27f;
    private float count = 0f;
    private float newPos = 0f;

    private void Update() {
        switch (moveMode) {
            case 0:
                break;
            case 1:
                count += 90 / (speed * Time.deltaTime);
                newPos = Mathf.Sin(count) * 3.27f;
                transform.position = new Vector3(transform.position.x, transform.position.y, newPos);
                Debug.Log("count: " + count + "   moveDistance: " + newPos);
                break;
            case 2:
                break;
        }
    }
}
