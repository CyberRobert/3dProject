using UnityEngine;

public class TrainMovement : MonoBehaviour
{
    public float speed = 3f;
    public float startX = -25f;
    public float endX = 25f;
    public float stopX = 0f;
    public float brakingDistance = 6f;

    private bool stopping = false;
    public bool IsStopped { get; private set; }

    void Update()
    {
        if (IsStopped)
            return;

        float currentSpeed = speed;
        float distance = stopX - transform.position.x;

        if (stopping && distance >= 0f)
        {
            currentSpeed = speed * Mathf.Clamp(
                distance / brakingDistance, 0.1f, 1f);

            if (distance <= currentSpeed * Time.deltaTime)
            {
                Vector3 position = transform.position;
                position.x = stopX;
                transform.position = position;

                IsStopped = true;
                return;
            }
        }

        transform.Translate(
            Vector3.right * currentSpeed * Time.deltaTime);

        if (transform.position.x >= endX)
        {
            Vector3 position = transform.position;
            position.x = startX;
            transform.position = position;
        }
    }

    public void StopTrain()
    {
        stopping = true;
    }
}
