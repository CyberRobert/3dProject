using UnityEngine;
using System.Collections;

public class StationStarter : MonoBehaviour
{
    [Header("Subway Doors")]
    public Transform leftDoor;
    public Transform rightDoor;

    [Header("Train Audio")]
    public AudioSource doorAudio;
    public AudioSource brakeAudio;

    public float doorSpeed = 0.5f;
    public float doorDistance = 1f;

    public void Start()
    {
        StartCoroutine(OpenTrainDoors());
    }

    IEnumerator OpenTrainDoors()
    {
        // Play break audio
        yield return new WaitForSeconds(1f);

        if (brakeAudio != null)
        {
            brakeAudio.Play();
        }

        yield return new WaitForSeconds(3f);

        if (brakeAudio != null)
        {
            brakeAudio.Stop();
        }


        // Plays door audio
        if (doorAudio != null)
        {
            doorAudio.Play();
        }

        yield return new WaitForSeconds(0.3f);

        // Set target and open doors
        Vector3 leftTarget = leftDoor.localPosition
            + Vector3.left * doorDistance;

        Vector3 rightTarget = rightDoor.localPosition
            + Vector3.right * doorDistance;

        while (leftDoor.localPosition != leftTarget ||
               rightDoor.localPosition != rightTarget)
        {
            leftDoor.localPosition = Vector3.MoveTowards(
                leftDoor.localPosition,
                leftTarget,
                doorSpeed * Time.deltaTime);

            rightDoor.localPosition = Vector3.MoveTowards(
                rightDoor.localPosition,
                rightTarget,
                doorSpeed * Time.deltaTime);

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
    }
}
