using UnityEngine;
using System.Collections;

public class StationStarter : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;

    public AudioSource doorAudio;

    public float doorSpeed = 0.5f;
    public float doorDistance = 1f;

    public void Start()
    {
        StartCoroutine(OpenTrainDoors());
    }

    IEnumerator OpenTrainDoors()
    {
        yield return new WaitForSeconds(3f);

        Vector3 leftTarget = leftDoor.localPosition
            + Vector3.left * doorDistance;

        Vector3 rightTarget = rightDoor.localPosition
            + Vector3.right * doorDistance;

        // Play the door-opening sound.
        if (doorAudio != null)
        {
            doorAudio.Play();
            yield return new WaitForSeconds(0.7f);
        }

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
