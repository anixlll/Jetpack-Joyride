using UnityEngine;

public class ObstacleMove : MonoBehaviour
{
    private readonly float deadZone = -45;
    void Update()
    {
        transform.position += GameManager.obstacleSpeed * Time.deltaTime * Vector3.left;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
