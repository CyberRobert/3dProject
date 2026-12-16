using UnityEngine;
using TMPro;
using System.Collections;

public class InnerDialogueManager : MonoBehaviour
{
    public TMP_Text dialogueText;
    public float displayDuration = 4f;
    public float fadeDuration = 1f;

    private Coroutine dialogueRoutine;

    void Awake()
    {
        dialogueText.text = "";
        dialogueText.alpha = 0f;
    }

    public void ShowDialogue(string message)
    {
        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
        }

        dialogueRoutine = StartCoroutine(
            DisplayDialogue(message));
    }

    IEnumerator DisplayDialogue(string message)
    {
        dialogueText.text = message;
        dialogueText.alpha = 1f;

        yield return new WaitForSeconds(displayDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            dialogueText.alpha = Mathf.Lerp(
                1f, 0f, elapsed / fadeDuration);

            yield return null;
        }

        dialogueText.alpha = 0f;
        dialogueText.text = "";
        dialogueRoutine = null;
    }
}
