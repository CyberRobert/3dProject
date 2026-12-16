using UnityEngine;

public class ClockAnomaly : MonoBehaviour
{
    public Transform hourHand;
    public Transform minuteHand;

    public float hourSpeed = 90f;
    public float minuteSpeed = 360f;

    void Update()
    {
        hourHand.Rotate(Vector3.up, -hourSpeed * Time.deltaTime);
        minuteHand.Rotate(Vector3.up, -minuteSpeed * Time.deltaTime);
    }
}
