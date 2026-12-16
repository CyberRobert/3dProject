using UnityEngine;
using System.Collections;

public class OpeningDialogue : MonoBehaviour
{
    public InnerDialogueManager dialogueManager;

    public float dialogueDelay = 3f;
    public float timeBetweenDialogues = 6f;

    private static bool dialogueShown = false;

    void Start()
    {
        if (!dialogueShown)
        {
            StartCoroutine(ShowOpeningDialogue());
        }
    }

    IEnumerator ShowOpeningDialogue()
    {
        yield return new WaitForSeconds(dialogueDelay);

        dialogueShown = true;

        dialogueManager.ShowDialogue(
            "<i>Is this my stop?</i>"
        );

        yield return new WaitForSeconds(timeBetweenDialogues);

        dialogueManager.ShowDialogue(
            "<i>Why does the station look kind of strange?</i>"
        );

        yield return new WaitForSeconds(timeBetweenDialogues);

        dialogueManager.ShowDialogue(
            "<b>Look carefully for anomalies and keep track of how many you encounter until the timer runs out.</b>"
        );
    }

    public static void ResetDialogue()
    {
        dialogueShown = false;
    }
}
