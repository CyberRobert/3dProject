using UnityEngine;
using System.Collections;

public class EndingSceneController : MonoBehaviour
{
    [Header("Player Controls")]
    public EndingPlayerMovement playerMovement;
    public MouseMovement mouseMovement;

    [Header("Train Doors")]
    public Transform leftDoor;
    public Transform rightDoor;

    public float doorDistance = 1f;
    public float doorSpeed = 0.5f;

    [Header("Train Audio")]
    public AudioSource brakeAudio;
    public AudioSource doorAudio;

    [Header("Inner Dialogue")]
    public InnerDialogueManager dialogueManager;
    public float dialogueDelay = 1f;
    public float timeBetweenDialogues = 6f;

    void Start()
    {
        playerMovement.enabled = false;
        mouseMovement.enabled = false;

        StartCoroutine(ArrivalSequence());
    }

    IEnumerator ArrivalSequence()
    {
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

        yield return new WaitForSeconds(1f);

        if (doorAudio != null)
        {
            doorAudio.Play();
        }

        yield return new WaitForSeconds(0.3f);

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

        playerMovement.enabled = true;
        mouseMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (dialogueManager != null)
        {
            yield return new WaitForSeconds(dialogueDelay);

            dialogueManager.ShowDialogue(
                "I think I made it out of that creepy station."
            );

            yield return new WaitForSeconds(timeBetweenDialogues);

            if (playerMovement.enabled)
            {
                dialogueManager.ShowDialogue(
                    "I need to get out of here and head to the exit."
                );
            }
        }
    }
}
